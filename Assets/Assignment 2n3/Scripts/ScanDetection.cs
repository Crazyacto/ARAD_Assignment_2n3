using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[Serializable]
public struct MarkerSceneGrouping //custom struct to link Ar markers to the scene
{
    public string ArMarkerName;
    public string sceneName;
}

public class ScanDetection : MonoBehaviour
{
    public ARTrackedImageManager mtrackedImageManager;
    public List<MarkerSceneGrouping> mMarkerSceneGrouping = new List<MarkerSceneGrouping>();

    private bool hasTriggered = false;

    //set up events
    private void OnEnable()
    {
        if (mtrackedImageManager != null) mtrackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }
    private void OnDisable() //remove event once no longer on this scene
    {
        if (mtrackedImageManager != null) mtrackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged); 
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        if (hasTriggered) return;

        foreach (var trackedImage in eventArgs.added)
        {
            if (TryChangeScene(trackedImage)) return;
        }
        foreach (var trackedImage in eventArgs.updated)//run when updated in case tracking state changes
        {
            if (TryChangeScene(trackedImage)) return;
        }
    }

    private bool TryChangeScene(ARTrackedImage trackedImage)
    {
        //only continue if ARCore has a proper lock on the marker
        if (trackedImage.trackingState != TrackingState.Tracking)
        {
            Debug.Log("Image not tracking properly");
            return false;
        }

        string detectedName = trackedImage.referenceImage.name;
        foreach (var grouping in mMarkerSceneGrouping)
        {
            if (string.Equals(grouping.ArMarkerName, detectedName))
            {
                hasTriggered = true;
                Debug.Log("Change Scene");

                //clear marker tracking state
                var arSession = FindAnyObjectByType<ARSession>();
                if (arSession != null) arSession.Reset();

                SceneManager.LoadScene(grouping.sceneName);
                return true;
            }
        }

        return false;
    }
}
