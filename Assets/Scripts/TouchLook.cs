using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class TouchLook : MonoBehaviour
{
    public static Vector2 LookDelta;

    [SerializeField] private bool logTouches = true;

    private static TouchLook activeInstance;
    private int fingerId = -1;

    private void OnEnable()
    {
        if (activeInstance == null)
            activeInstance = this;
    }

    private void OnDisable()
    {
        if (activeInstance != this)
            return;

        activeInstance = null;
        LookDelta = Vector2.zero;
        fingerId = -1;
    }

    void Update()
    {
        if (activeInstance == null)
            activeInstance = this;

        if (activeInstance != this)
            return;

        LookDelta = Vector2.zero;

        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null)
        {
            fingerId = -1;
            return;
        }

        int touchCount = 0;
        TouchControl lookTouch = null;

        foreach (TouchControl touch in touchscreen.touches)
        {
            if (!touch.press.isPressed)
                continue;

            touchCount++;

            int currentFingerId = touch.touchId.ReadValue();
            Vector2 position = touch.position.ReadValue();

            if (fingerId == -1)
            {
                if (position.x < Screen.width * 0.5f)
                    continue;

                fingerId = currentFingerId;
            }

            if (currentFingerId != fingerId)
                continue;

            lookTouch = touch;
        }

        if (logTouches && touchCount > 0)
            Debug.Log("Touch Count: " + touchCount);

        if (lookTouch == null)
        {
            fingerId = -1;
            return;
        }

        Vector2 delta = lookTouch.delta.ReadValue();

        if (delta.sqrMagnitude <= 0f)
            return;

        LookDelta = delta;

        if (logTouches)
            Debug.Log("Touch Delta: " + delta);
    }
}
