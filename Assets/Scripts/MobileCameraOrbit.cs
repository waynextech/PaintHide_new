using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MobileCameraOrbit : MonoBehaviour
{
    public Transform player;

    public float sensitivity = 0.2f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch = 15f;

    private Vector3 offset = new Vector3(0f, 1.6f, 0f);

    private Vector2 lookInput;

    void Start()
    {
        yaw = player.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        transform.position = player.position + offset;

        yaw += lookInput.x * sensitivity * Time.deltaTime;
        pitch -= lookInput.y * sensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}