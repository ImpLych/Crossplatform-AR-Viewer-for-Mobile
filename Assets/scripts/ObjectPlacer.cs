using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Simplified object placer: tap anywhere on screen to place the model.
/// First tries AR raycast against detected planes.
/// If no plane hit, places the model at a fixed distance in front of the camera.
/// Hides plane visualization after model is placed.
/// </summary>
[RequireComponent(typeof(ARRaycastManager))]
public class ObjectPlacer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GLBModelLoader modelLoader;
    [SerializeField] private ARPlaneDetector planeDetector;

    [Header("Placement Settings")]
    [SerializeField] private float fallbackDistance = 1.5f; // meters in front of camera

    private ARRaycastManager _raycastManager;
    private readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();

    private GameObject _placedObject;
    private bool _modelReady;
    private Camera _arCamera;

    public bool HasPlacedObject => _placedObject != null;
    public GameObject PlacedObject => _placedObject;

    private void Awake()
    {
        _raycastManager = GetComponent<ARRaycastManager>();
    }

    private void Start()
    {
        _arCamera = Camera.main;

        if (modelLoader != null)
            modelLoader.OnModelLoaded += HandleModelLoaded;
    }

    private void OnDestroy()
    {
        if (modelLoader != null)
            modelLoader.OnModelLoaded -= HandleModelLoaded;
    }

    private void Update()
    {
        if (!_modelReady || _placedObject != null) return;

        var touchscreen = Touchscreen.current;
        if (touchscreen == null) return;

        var primaryTouch = touchscreen.primaryTouch;
        if (primaryTouch.press.wasPressedThisFrame)
        {
            // Ignore if touching UI
            Vector2 touchPosition = primaryTouch.position.ReadValue();

            // Check if touch is on a UI element
            if (UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(primaryTouch.touchId.ReadValue()))
            {
                return; // Touch is on UI, ignore
            }

            TryPlaceObject(touchPosition);
        }
    }

    private void TryPlaceObject(Vector2 screenPosition)
    {
        Vector3 placePosition;
        Quaternion placeRotation = Quaternion.identity;

        // Try AR raycast first
        if (_raycastManager.Raycast(screenPosition, _hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = _hits[0].pose;
            placePosition = hitPose.position;
            placeRotation = hitPose.rotation;
            Debug.Log($"[ObjectPlacer] Placing on detected plane at {placePosition}");
        }
        else
        {
            // Fallback: place at fixed distance in front of camera
            Ray ray = _arCamera.ScreenPointToRay(screenPosition);
            placePosition = ray.origin + ray.direction * fallbackDistance;
            Debug.Log($"[ObjectPlacer] No plane hit — placing at {fallbackDistance}m ahead: {placePosition}");
        }

        PlaceObjectAt(placePosition, placeRotation);
    }

    private void PlaceObjectAt(Vector3 position, Quaternion rotation)
    {
        if (modelLoader.CurrentModel == null)
        {
            Debug.LogError("[ObjectPlacer] No model to place!");
            return;
        }

        _placedObject = modelLoader.CurrentModel;
        _placedObject.transform.position = position;
        _placedObject.transform.rotation = rotation;
        _placedObject.SetActive(true);

        // Hide plane visualization after placing
        if (planeDetector != null)
        {
            planeDetector.SetPlanesActive(false);
        }

        _modelReady = false;

        Debug.Log($"[ObjectPlacer] Model placed at {position}. Renderers active: " +
                  $"{_placedObject.GetComponentsInChildren<Renderer>().Length}");
    }

    private void HandleModelLoaded(GameObject model)
    {
        _modelReady = true;
        Debug.Log("[ObjectPlacer] Model ready for placement — tap anywhere on screen.");
    }

    public void RemovePlacedObject()
    {
        if (_placedObject != null)
        {
            Destroy(_placedObject);
            _placedObject = null;
        }

        // Show planes again
        if (planeDetector != null)
        {
            planeDetector.SetPlanesActive(true);
        }

        _modelReady = false;
        Debug.Log("[ObjectPlacer] Placed object removed.");
    }
}
