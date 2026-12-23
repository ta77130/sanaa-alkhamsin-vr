using UnityEngine;
using Unity.XR.PXR;

public class PICOInteraction : MonoBehaviour
{
    public GameObject streetObject;
    public float moveSpeed = 2.0f;

    void Start()
    {
        Debug.Log("PICO Interaction started for Sanaa Al Khamsin Street");
        PXR_Plugin.System.GetDeviceName();
        PXR_Plugin.Boundary.GetBoundaryDimensions(out Vector3 size);
        Debug.Log("PICO boundary size: " + size);
    }

    void Update()
    {
        bool leftConnected = PXR_Input.IsControllerConnected(PXR_Input.Controller.LeftController);
        bool rightConnected = PXR_Input.IsControllerConnected(PXR_Input.Controller.RightController);

        if (rightConnected)
        {
            PXR_Input.GetControllerPredictPosition(PXR_Input.Controller.RightController, 0.05f, out Vector3 pos);
            PXR_Input.GetControllerPredictRotation(PXR_Input.Controller.RightController, 0.05f, out Quaternion rot);
            Debug.Log("PICO right controller pos: " + pos + " rot: " + rot);
        }

        if (leftConnected)
        {
            PXR_Input.GetControllerPredictPosition(PXR_Input.Controller.LeftController, 0.05f, out Vector3 leftPos);
            transform.position = leftPos * 0.1f;
        }
    }
}
