using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the AR Viewer UI: Load Model button, Reset button, and status text.
/// Wires together the AR components.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button loadModelButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Text statusText;

    [Header("AR Components")]
    [SerializeField] private ARPlaneDetector planeDetector;
    [SerializeField] private GLBModelLoader modelLoader;
    [SerializeField] private ObjectPlacer objectPlacer;
    [SerializeField] private NativeFilePicker filePicker;

    private void Start()
    {
        // Wire up buttons
        if (loadModelButton != null)
            loadModelButton.onClick.AddListener(OnLoadModelPressed);

        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnResetPressed);
            resetButton.gameObject.SetActive(false); // Hidden until model is placed
        }

        // Wire up events
        if (planeDetector != null)
            planeDetector.OnPlanesDetected += HandlePlanesDetected;

        if (modelLoader != null)
        {
            modelLoader.OnModelLoaded += HandleModelLoaded;
            modelLoader.OnModelLoadFailed += HandleModelLoadFailed;
        }

        if (filePicker != null)
        {
            filePicker.OnFilePicked += HandleFilePicked;
            filePicker.OnPickCancelled += HandlePickCancelled;
        }

        SetStatus("Move your phone to scan surfaces...");
    }

    private void OnDestroy()
    {
        if (planeDetector != null)
            planeDetector.OnPlanesDetected -= HandlePlanesDetected;

        if (modelLoader != null)
        {
            modelLoader.OnModelLoaded -= HandleModelLoaded;
            modelLoader.OnModelLoadFailed -= HandleModelLoadFailed;
        }

        if (filePicker != null)
        {
            filePicker.OnFilePicked -= HandleFilePicked;
            filePicker.OnPickCancelled -= HandlePickCancelled;
        }
    }

    private void Update()
    {
        // Show reset button only when a model is placed
        if (resetButton != null && objectPlacer != null)
        {
            resetButton.gameObject.SetActive(objectPlacer.HasPlacedObject);
        }
    }

    // ─── Button Handlers ────────────────────────────────────────────

    private void OnLoadModelPressed()
    {
        SetStatus("Opening file picker...");
        filePicker.PickGLBFile();
    }

    private void OnResetPressed()
    {
        if (objectPlacer != null)
        {
            objectPlacer.RemovePlacedObject();
        }

        if (modelLoader != null)
        {
            modelLoader.DestroyCurrentModel();
        }

        SetStatus("Model removed. Tap 'Load Model' to start again.");
    }

    // ─── Event Handlers ─────────────────────────────────────────────

    private void HandlePlanesDetected()
    {
        SetStatus("Surfaces detected! Load a GLB model to get started.");
    }

    private void HandleFilePicked(string filePath)
    {
        SetStatus("Loading model...");
        modelLoader.LoadModel(filePath);
    }

    private void HandlePickCancelled(string reason)
    {
        SetStatus($"File selection cancelled: {reason}");
    }

    private void HandleModelLoaded(GameObject model)
    {
        SetStatus("Model loaded! Tap on a surface to place it.");
    }

    private void HandleModelLoadFailed(string error)
    {
        SetStatus($"Failed to load model: {error}");
    }

    // ─── Helpers ────────────────────────────────────────────────────

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        Debug.Log($"[UIManager] {message}");
    }
}
