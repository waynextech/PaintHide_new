using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Settings")]
    public float mouseSensitivity = 0.15f;
    public float touchSensitivity = 0.08f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    float yaw;
    float pitch = 15f;

    Vector3 offset = new Vector3(0f, 1.6f, 0f);

    void Start()
    {
        if (player != null)
            yaw = player.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        transform.position = player.position + offset;

#if UNITY_EDITOR || UNITY_STANDALONE

        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
        }

#else

        Vector2 delta = TouchLook.LookDelta;

        yaw += delta.x * touchSensitivity;
        pitch -= delta.y * touchSensitivity;

#endif

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}