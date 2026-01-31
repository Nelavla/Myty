using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Handles touch/mouse input for panning and zooming the map.
/// Attach to the MapContainer GameObject.
/// </summary>
public class MapInputHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
{
    [Header("References")]
    [SerializeField] private OSMMapLoader mapLoader;

    // Event fired when user manually interacts with map (pan/zoom)
    public event Action OnUserInteraction;

    [Header("Pan Settings")]
    [SerializeField] private float panSensitivity = 1f;
    [SerializeField] private bool invertPan = false;

    [Header("Zoom Settings")]
    [SerializeField] private float scrollZoomSensitivity = 0.15f;
    [SerializeField] private float pinchZoomSensitivity = 0.005f;
    [SerializeField] private float pinchMinDistance = 50f;
    [SerializeField] private int minZoom = 1;
    [SerializeField] private int maxZoom = 19;

    [Header("Inertia")]
    [SerializeField] private bool enableInertia = true;
    [SerializeField] [Range(0.9f, 0.99f)] private float inertiaFriction = 0.95f; // Higher = longer coast
    [SerializeField] private float minInertiaSpeed = 0.5f; // Stop when below this speed

    // Touch state
    private bool _isDragging;
    private Vector2 _lastPointerPosition;
    private float _lastPinchDistance;
    private bool _isPinching;
    private int _activePointerCount;

    // Inertia state
    private Vector2 _velocity;
    private Vector2 _lastDragPositions;
    private float _lastDragTime;

    // Accumulated zoom for smooth scroll-wheel zooming
    private float _accumulatedZoom;

    private void Update()
    {
        HandleTouchInput();
        HandleInertia();
    }

    private void HandleTouchInput()
    {
        int touchCount = Input.touchCount;

        if (touchCount == 2)
        {
            HandlePinchZoom();
        }
        else if (touchCount < 2 && _isPinching)
        {
            _isPinching = false;
        }
    }

    private void HandlePinchZoom()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        float currentDistance = Vector2.Distance(touch0.position, touch1.position);

        if (!_isPinching)
        {
            _isPinching = true;
            _lastPinchDistance = currentDistance;
            _isDragging = false;
            _velocity = Vector2.zero;
            _accumulatedZoom = 0f;
            return;
        }

        if (currentDistance < pinchMinDistance)
        {
            _lastPinchDistance = currentDistance;
            return;
        }

        float pinchDelta = currentDistance - _lastPinchDistance;
        _accumulatedZoom += pinchDelta * pinchZoomSensitivity;

        if (Mathf.Abs(_accumulatedZoom) >= 1f)
        {
            int zoomDelta = (int)_accumulatedZoom;
            int newZoom = Mathf.Clamp(mapLoader.CurrentZoom + zoomDelta, minZoom, maxZoom);

            if (newZoom != mapLoader.CurrentZoom)
            {
                Vector2 pinchCenter = (touch0.position + touch1.position) / 2f;
                ZoomAtPoint(newZoom, pinchCenter);
                OnUserInteraction?.Invoke();
            }

            _accumulatedZoom -= zoomDelta;
        }

        _lastPinchDistance = currentDistance;
    }

    private void HandleInertia()
    {
        if (!enableInertia || _isDragging || _isPinching) return;

        if (_velocity.magnitude > minInertiaSpeed)
        {
            // Apply velocity (already in pixels per frame at 60fps)
            mapLoader.Pan(_velocity);

            // Exponential friction decay - feels like Google Maps
            _velocity *= inertiaFriction;
        }
        else
        {
            _velocity = Vector2.zero;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _activePointerCount++;

        if (_activePointerCount == 1)
        {
            _isDragging = true;
            _lastPointerPosition = eventData.position;
            _velocity = Vector2.zero; // Stop inertia when touching
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _activePointerCount = Mathf.Max(0, _activePointerCount - 1);

        if (_activePointerCount == 0)
        {
            _isDragging = false;
            // _velocity is already set from last drag delta
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_isPinching || Input.touchCount > 1) return;

        Vector2 delta = eventData.position - _lastPointerPosition;

        // Invert X to match expected drag direction (drag right = map moves right)
        delta.x = -delta.x;

        if (invertPan) delta = -delta;

        delta *= panSensitivity;

        mapLoader.Pan(delta);

        // Notify that user is manually interacting
        OnUserInteraction?.Invoke();

        // Store velocity for inertia (just use the delta directly)
        if (enableInertia)
        {
            _velocity = delta;
        }

        _lastPointerPosition = eventData.position;
    }

    public void OnScroll(PointerEventData eventData)
    {
        float scrollDelta = eventData.scrollDelta.y;

        _accumulatedZoom += scrollDelta * scrollZoomSensitivity;

        if (Mathf.Abs(_accumulatedZoom) >= 1f)
        {
            int zoomDelta = (int)_accumulatedZoom;
            int newZoom = Mathf.Clamp(mapLoader.CurrentZoom + zoomDelta, minZoom, maxZoom);

            if (newZoom != mapLoader.CurrentZoom)
            {
                ZoomAtPoint(newZoom, eventData.position);
                OnUserInteraction?.Invoke();
            }

            _accumulatedZoom -= zoomDelta;
        }
    }

    private void ZoomAtPoint(int newZoom, Vector2 screenPoint)
    {
        _ = mapLoader.ZoomTo(newZoom);
    }

    public void PanTo(double lat, double lng)
    {
        _velocity = Vector2.zero;
        mapLoader.SetCenter(lat, lng);
    }

    public void StopInertia()
    {
        _velocity = Vector2.zero;
    }
}
