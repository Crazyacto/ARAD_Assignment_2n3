using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARLightEstimater : MonoBehaviour
{
    public ARCameraManager mArCameraManager;

    private Light sceneLight;


    private void Awake()
    {
        sceneLight = GetComponent<Light>();
    }

    //set up events
    private void OnEnable()
    {
        if (mArCameraManager != null) mArCameraManager.frameReceived += OnCameraFrameReceived;
    }
    private void OnDisable()//remove event once no longer on this scene
    {
        if (mArCameraManager != null) mArCameraManager.frameReceived -= OnCameraFrameReceived;
    }

    //change brightness and colour tint using light estimation
    private void OnCameraFrameReceived(ARCameraFrameEventArgs args)
    {
        if (args.lightEstimation.averageBrightness.HasValue)
        {
            sceneLight.intensity = args.lightEstimation.averageBrightness.Value;
        }

        if (args.lightEstimation.colorCorrection.HasValue)
        {
            sceneLight.color = args.lightEstimation.colorCorrection.Value;
        }
    }
}
