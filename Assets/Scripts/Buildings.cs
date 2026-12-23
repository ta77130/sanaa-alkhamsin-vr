using UnityEngine;
using Unity.XR.PXR;

public class Buildings : MonoBehaviour
{
    void Start()
    {
        PXR_Plugin.Boundary.GetBoundaryDimensions(out Vector3 size);
        Debug.Log("Sanaa historic buildings in PICO boundary: " + size);
        PXR_Plugin.System.GetDeviceName();
    }

    void Update()
    {
        bool connected = PXR_Input.IsControllerConnected(PXR_Input.Controller.RightController);
        Debug.Log("PICO controller connected: " + connected);
    }
}
