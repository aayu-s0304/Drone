using UnityEngine;
using UnityEngine.InputSystem;

public class GimbalController : MonoBehaviour
{
    [Header("References")]
    public Transform pitchPivot;   // Gimbal_Pitch

    [Header("Gimbal Settings")]
    public float panSpeed = 80f;
    public float tiltSpeed = 60f;
    public float minTilt = -35f;
    public float maxTilt = 35f;

    float currentTilt = 0f;

    void Update()
    {
        HandlePan();
        HandleTilt();
    }

    void HandlePan()
    {
        float pan = 0f;

        if (Keyboard.current.jKey.isPressed) pan = -1f;
        if (Keyboard.current.lKey.isPressed) pan = 1f;

        transform.Rotate(Vector3.up * pan * panSpeed * Time.deltaTime, Space.Self);
    }

    void HandleTilt()
    {
        float tilt = 0f;

        if (Keyboard.current.iKey.isPressed) tilt = 1f;
        if (Keyboard.current.kKey.isPressed) tilt = -1f;

        currentTilt += tilt * tiltSpeed * Time.deltaTime;
        currentTilt = Mathf.Clamp(currentTilt, minTilt, maxTilt);

        pitchPivot.localRotation = Quaternion.Euler(currentTilt, 0f, 0f);
    }
}
