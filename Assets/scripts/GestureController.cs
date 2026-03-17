using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles pinch-to-scale and single-finger-drag-to-rotate gestures
/// for the placed AR object. Automatically finds ObjectPlacer.
/// </summary>
public class GestureController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ObjectPlacer objectPlacer;

    [Header("Scale Settings")]
    [SerializeField] private float minScale = 0.001f;   // Very small limit
    [SerializeField] private float maxScale = 100f;    // Very large limit

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 0.2f;

    private float _previousPinchDistance;
    private bool _isPinching;
    private Vector2 _previousDragPosition;
    private bool _isDragging;

    private void Awake()
    {
        if (objectPlacer == null)
            objectPlacer = FindObjectOfType<ObjectPlacer>();
    }

    private void Update()
    {
        if (objectPlacer == null || !objectPlacer.HasPlacedObject) return;

        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return;

        int activeTouches = GetActiveTouchCount(touchscreen);

        if (activeTouches == 2)
        {
            HandlePinchToScale(touchscreen);
            _isDragging = false;
        }
        else if (activeTouches == 1)
        {
            HandleDragToRotate(touchscreen);
            _isPinching = false;
        }
        else
        {
            _isPinching = false;
            _isDragging = false;
        }
    }

    private int GetActiveTouchCount(Touchscreen touchscreen)
    {
        int count = 0;
        foreach (var touch in touchscreen.touches)
        {
            if (touch.press.isPressed) count++;
        }
        return count;
    }

    private void HandlePinchToScale(Touchscreen touchscreen)
    {
        Vector2 touch0Pos = Vector2.zero;
        Vector2 touch1Pos = Vector2.zero;
        int touchIndex = 0;

        foreach (var touch in touchscreen.touches)
        {
            if (!touch.press.isPressed) continue;

            if (touchIndex == 0) touch0Pos = touch.position.ReadValue();
            else if (touchIndex == 1) touch1Pos = touch.position.ReadValue();
            touchIndex++;

            if (touchIndex >= 2) break;
        }

        float currentDistance = Vector2.Distance(touch0Pos, touch1Pos);

        if (!_isPinching)
        {
            _isPinching = true;
            _previousPinchDistance = currentDistance;
            return;
        }

        // Avoid division by zero
        if (_previousPinchDistance <= 0.001f)
        {
            _previousPinchDistance = currentDistance;
            return;
        }

        // Proper relative scaling: current distance / previous distance
        float scaleMultiplier = currentDistance / _previousPinchDistance;

        Transform target = objectPlacer.PlacedObject.transform;
        Vector3 newScale = target.localScale * scaleMultiplier;

        // Clamp
        float clampedScale = Mathf.Clamp(newScale.x, minScale, maxScale);
        target.localScale = Vector3.one * clampedScale;

        _previousPinchDistance = currentDistance;
    }

    private void HandleDragToRotate(Touchscreen touchscreen)
    {
        var primaryTouch = touchscreen.primaryTouch;
        Vector2 currentPos = primaryTouch.position.ReadValue();

        // Check if touching UI to prevent rotating when interacting with UI
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(primaryTouch.touchId.ReadValue()))
        {
            _isDragging = false;
            return;
        }

        if (!_isDragging)
        {
            // Only start dragging if touch actually moved a bit, to separate from a tap
            if (primaryTouch.press.wasPressedThisFrame) return;

            _isDragging = true;
            _previousDragPosition = currentPos;
            return;
        }

        float deltaX = currentPos.x - _previousDragPosition.x;

        if (Mathf.Abs(deltaX) > 0.5f)
        {
            Transform target = objectPlacer.PlacedObject.transform;
            target.Rotate(Vector3.up, -deltaX * rotationSpeed, Space.World);
        }

        _previousDragPosition = currentPos;
    }
}
