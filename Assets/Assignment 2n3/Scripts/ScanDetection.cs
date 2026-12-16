using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[Serializable]
public struct MarkerSceneGrouping
{
    public string ArMarkerName;
    public string sceneName;
}

//Note: put name of scene inside the 
public class ScanDetection : MonoBehaviour
{
    public ARTrackedImageManager mtrackedImageManager;
    public List<MarkerSceneGrouping> mMarkerSceneGrouping = new List<MarkerSceneGrouping>();

    private bool hasTriggered = false;

    private void OnEnable()
    {
        if (mtrackedImageManager != null) mtrackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    private void OnDisable()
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

        foreach (var trackedImage in eventArgs.updated)
        {
            if (TryChangeScene(trackedImage)) return;
        }
    }

    private bool TryChangeScene(ARTrackedImage trackedImage)
    {
        //only continue if ARCore has a solid lock on the marker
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
                SceneManager.LoadScene(grouping.sceneName);
                return true;
            }
        }

        return false;
    }
}
