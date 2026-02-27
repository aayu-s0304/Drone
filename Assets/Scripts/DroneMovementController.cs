using UnityEngine;
using UnityEngine.InputSystem;

public class DroneMovementController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float verticalSpeed = 4f;
    public float yawSpeed = 80f;

    void Update()
    {
        HandleMovement();
        HandleVerticalMovement();
        HandleYawRotation();
    }

    void HandleMovement()
    {
        Vector3 moveDir = Vector3.zero;

        if (Keyboard.current.sKey.isPressed) moveDir.z += 1;
        if (Keyboard.current.wKey.isPressed) moveDir.z -= 1;
        if (Keyboard.current.dKey.isPressed) moveDir.x -= 1;
        if (Keyboard.current.aKey.isPressed) moveDir.x += 1;

        transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.Self);
    }

    void HandleVerticalMovement()
    {
        if (Keyboard.current.upArrowKey.isPressed)
            transform.Translate(Vector3.up * verticalSpeed * Time.deltaTime, Space.World);

        if (Keyboard.current.downArrowKey.isPressed)
            transform.Translate(Vector3.down * verticalSpeed * Time.deltaTime, Space.World);
    }

    void HandleYawRotation()
    {
        float yaw = 0f;

        if (Keyboard.current.qKey.isPressed) yaw = -1f;
        if (Keyboard.current.eKey.isPressed) yaw = 1f;

        transform.Rotate(Vector3.up * yaw * yawSpeed * Time.deltaTime, Space.World);
    }
}
