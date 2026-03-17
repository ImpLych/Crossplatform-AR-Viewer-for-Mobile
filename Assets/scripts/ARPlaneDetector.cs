using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Manages AR plane detection. Attach to the same GameObject as ARPlaneManager (XR Origin).
/// </summary>
[RequireComponent(typeof(ARPlaneManager))]
public class ARPlaneDetector : MonoBehaviour
{
    /// <summary>Fired when at least one plane has been detected.</summary>
    public event Action OnPlanesDetected;

    private ARPlaneManager _planeManager;
    private bool _planesDetected;

    private void Awake()
    {
        _planeManager = GetComponent<ARPlaneManager>();
    }

    private void OnEnable()
    {
        _planeManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    private void OnDisable()
    {
        _planeManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        // Hide the ugly yellow plane visualizers by disabling their renderers
        foreach (var plane in args.added)
        {
            var meshRenderer = plane.GetComponent<MeshRenderer>();
            if (meshRenderer != null) meshRenderer.enabled = false;

            var lineRenderer = plane.GetComponent<UnityEngine.XR.ARFoundation.ARPlaneMeshVisualizer>();
            if (lineRenderer != null) lineRenderer.enabled = false;
        }

        if (!_planesDetected && args.added.Count > 0)
        {
            _planesDetected = true;
            OnPlanesDetected?.Invoke();
        }
    }

    /// <summary>
    /// Toggle plane visualization on/off.
    /// </summary>
    public void SetPlanesActive(bool active)
    {
        foreach (var plane in _planeManager.trackables)
        {
            plane.gameObject.SetActive(active);
        }
    }

    /// <summary>
    /// Returns true if at least one plane has been detected.
    /// </summary>
    public bool HasDetectedPlanes => _planesDetected;
}
