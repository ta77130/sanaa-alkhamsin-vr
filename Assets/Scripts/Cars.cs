using UnityEngine;
using Unity.XR.PICO;

public class Cars : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Sanaa street cars moving in Unity for PICO");
        Debug.Log("PICO emulator and PICO 4 headset supported");
    }

    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime);
    }
}
