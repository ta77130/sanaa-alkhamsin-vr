using UnityEngine;
using Unity.XR.PXR;

public class Cars : MonoBehaviour
{
    void Start()
    {
        PXR_Plugin.System.GetDeviceName();
        Debug.Log("Sanaa street cars moving in Unity for PICO");
        Debug.Log("PICO emulator and PICO 4 headset supported");
    }

    void Update()
    {
        PXR_Input.GetControllerPredictPosition(PXR_Input.Controller.RightController, 0.05f, out Vector3 pos);
        transform.Translate(Vector3.forward * Time.deltaTime);
        Debug.Log("PICO controller position: " + pos);
    }
}
