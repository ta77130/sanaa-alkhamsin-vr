using UnityEngine;
using Unity.XR.PXR;

public class PlayerController : MonoBehaviour
{
    public float speed = 3.0f;
    public Transform playerRig;

    void Start()
    {
        Debug.Log("PlayerController for Sanaa Al Khamsin VR started");
        PXR_Plugin.System.GetDeviceName();
    }

    void Update()
    {
        float h = 0f;
        float v = 0f;

        if (PXR_Input.IsControllerConnected(PXR_Input.Controller.LeftController))
        {
            Vector2 axis = PXR_Input.GetJoystick(PXR_Input.Controller.LeftController);
            h = axis.x;
            v = axis.y;
        }

        Vector3 move = new Vector3(h, 0, v) * speed * Time.deltaTime;
        if (playerRig != null)
        {
            playerRig.Translate(move);
        }
        else
        {
            transform.Translate(move);
        }

        if (PXR_Input.GetControllerTriggerValue(PXR_Input.Controller.RightController) > 0.8f)
        {
            Debug.Log("PICO right trigger pressed in Sanaa street");
        }
    }
}
