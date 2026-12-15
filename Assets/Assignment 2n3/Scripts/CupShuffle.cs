using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

public class CupShuffle : MonoBehaviour
{
    [SerializeField] public ARSession arSession;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartXR());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator StartXR()
    {
        var xrManager = XRGeneralSettings.Instance.Manager;

        if (xrManager.activeLoader == null)
        {
            yield return xrManager.InitializeLoader();
        }

        if (xrManager.activeLoader == null)
        {
            Debug.Log("Initialising XR Failed. Check Editor or Player log");
            yield break;
        }

        xrManager.StartSubsystems();
        if (arSession != null)
        {
            arSession.enabled = true;
            Debug.Log("ARCore Up!");
        }
    }

    private void StopXR()
    {
        var xrManager = XRGeneralSettings.Instance.Manager;

        if (xrManager != null && xrManager.isInitializationComplete)
        {
            if (arSession != null)
            {
                arSession.enabled = false;
            }

            xrManager.StopSubsystems();
            xrManager.DeinitializeLoader();
        }
    }
}
