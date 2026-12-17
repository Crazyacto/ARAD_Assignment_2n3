using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARMinigamePlacer : MonoBehaviour
{
    public GameObject mPlacementIndicatorPrefab;
    public GameObject mMinigamePrefab;

    public MinigameUI mMinigameUI;

    private ARRaycastManager raycastManager;
    private ARPlaneManager planeManager;
    private Camera arCamera;

    private GameObject spawnedIndicator;
    private Pose placementPose;
    private bool isPlacementPoseValid = false;
    private bool isGamePlaced = false;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        planeManager = GetComponent<ARPlaneManager>();
        arCamera = Camera.main;
        
        spawnedIndicator = Instantiate(mPlacementIndicatorPrefab);
        spawnedIndicator.SetActive(false);
    }

    private void Start()
    {
        mMinigameUI.ShowTip();
    }

    private void Update()
    {
        if (isGamePlaced) return;

        UpdatePlacementPose();
        UpdatePlacementIndicator();

        if (isPlacementPoseValid && WasScreenTapped())
        {
            PlaceMinigame();
        }
    }

    private void UpdatePlacementPose()
    {
        Vector2 screencenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        isPlacementPoseValid = raycastManager.Raycast(screencenter, hits, TrackableType.PlaneWithinPolygon);

        if (isPlacementPoseValid)
        {
            placementPose = hits[0].pose;

            //rotate the game to face the player horizontally
            Vector3 cameraForward = arCamera.transform.forward;
            Vector3 cameraBearing = new Vector3(cameraForward.x, 0f, cameraForward.z).normalized;
            //check in case camera is facing directly up or down
            if (cameraBearing.sqrMagnitude > 0.0001f)
            {
                placementPose.rotation = Quaternion.LookRotation(cameraBearing);
            }
        }
    }

    private void UpdatePlacementIndicator()
    {
        if (spawnedIndicator == null) return;

        if (isPlacementPoseValid)
        {
            spawnedIndicator.SetActive(true);
            spawnedIndicator.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
        }
        else
        {
            spawnedIndicator.SetActive(false);
        }
    }

    private void PlaceMinigame()
    {
        isGamePlaced = true;

        //spawn minigame at the pos and rot of indicator
        GameObject spawnedGame = Instantiate(mMinigamePrefab, placementPose.position, placementPose.rotation);

        var shuffleManager = spawnedGame.GetComponent<CupShuffleManager>();
        if (shuffleManager != null) mMinigameUI.Init(shuffleManager);

        //hide the indicator
        if (spawnedIndicator != null) spawnedIndicator.SetActive(false);

        //stop scanning
        planeManager.enabled = false;
    }

    private bool WasScreenTapped()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Debug.Log("Screen Tapped");
            return true;
        }
        return false;
    }
}
