using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform player;
    public float mouseSensitivity = 150f;
    public float followSpeed = 12f;

    float pitch = 15f;
    float yaw = 0f;

    void Start()
    {
    #if !UNITY_ANDROID && !UNITY_IOS
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    #endif

        transform.position = player.position;
    }

    void LateUpdate()
    {
        transform.position = player.position;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, -30f, 60f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}