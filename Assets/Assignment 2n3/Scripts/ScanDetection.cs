using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using Vuforia;

public class ScanDetection : MonoBehaviour
{
    private bool debounce = true;
    
    void Awake()
    {
        Debug.Log("ARCore Status: " + XRGeneralSettings.Instance.Manager.activeLoader);
    }
    
    void Start()
    {
        debounce = true;
    }
    
    public void LockedOn()
    {
        if (debounce)
        {
            debounce = false;
            StartCoroutine(StopVuforia());
            return;
        }
    }

    public void LockedOff()
    {
        Debug.Log("Goodbye!");
    }

    private IEnumerator StopVuforia()
    {
        yield return null;

        //shut down vuforia to release the camera
        if (VuforiaApplication.Instance.IsInitialized)
        {
            VuforiaApplication.Instance.Deinit();
        }
        
        Debug.Log("Changing Scene!");
        SceneManager.LoadScene("CupShuffle");
    }
}
