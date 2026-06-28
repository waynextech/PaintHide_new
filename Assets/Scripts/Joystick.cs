using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;

    [SerializeField] private float handleRange = 80f;
    [SerializeField] private float handleSpeed = 15f;

    public Vector2 InputDirection { get; private set; }
    public float Magnitude => InputDirection.magnitude;

    private Camera uiCamera;

    private void Start()
    {
        // Screen Space - Overlay Canvas
        uiCamera = null;

        InputDirection = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            uiCamera,
            out localPoint))
        {
            Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);

            handle.anchoredPosition = Vector2.Lerp(
            handle.anchoredPosition,
            clamped,
            handleSpeed * Time.deltaTime * 60f
            );

            InputDirection = clamped / handleRange;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputDirection = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}