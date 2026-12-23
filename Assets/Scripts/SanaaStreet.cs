using UnityEngine;
using Unity.XR.PXR;

public class SanaaStreet : MonoBehaviour
{
    void Start()
    {
        string device = PXR_Plugin.System.GetDeviceName();
        Debug.Log("Sanaa Al Khamsin Street on PICO device: " + device);
        PXR_Plugin.Render.SetEyeBufferWidth(1920);
    }

    void Update()
    {
        PXR_Input.GetControllerPredictRotation(PXR_Input.Controller.LeftController, 0.05f, out Quaternion rot);
        Debug.Log("PICO controller rotation: " + rot);
    }
}
