using System;
using System.Threading.Tasks;
using UnityEngine;
using GLTFast;

/// <summary>
/// Loads a GLB/GLTF model from a file path at runtime using glTFast.
/// Auto-normalizes scale exactly to targetSize.
/// </summary>
public class GLBModelLoader : MonoBehaviour
{
    public event Action<GameObject> OnModelLoaded;
    public event Action<string> OnModelLoadFailed;

    [Header("Settings")]
    [SerializeField] private float targetSize = 0.3f; // Target size in meters

    private GameObject _currentModel;

    public GameObject CurrentModel => _currentModel;

    public async void LoadModel(string filePath)
    {
        DestroyCurrentModel();

        try
        {
            Debug.Log($"[GLBModelLoader] Loading from: {filePath}");

            // Create ImportSettings to ensure correct mipmaps and filtering
            var importSettings = new ImportSettings
            {
                GenerateMipMaps = true,
                AnisotropicFilterLevel = 3,
                NodeNameMethod = NameImportMethod.OriginalUnique
            };
            
            // Rely on glTFast's default pipeline detection, since IncludeShaders.cs
            // will guarantee the shaders aren't stripped on Android.
            var gltf = new GltfImport();

            string uri = filePath;
            if (!filePath.StartsWith("file://"))
                uri = "file://" + filePath;

            // Load the model
            bool success = await gltf.Load(uri, importSettings);

            if (success)
            {
                _currentModel = new GameObject("LoadedGLBModel");

                bool instantiateSuccess = await gltf.InstantiateMainSceneAsync(_currentModel.transform);

                if (instantiateSuccess)
                {
                    // Check renderers; if main scene is empty, load all scenes
                    var renderers = _currentModel.GetComponentsInChildren<Renderer>(true);
                    Debug.Log($"[GLBModelLoader] Found {renderers.Length} renderers in model");

                    if (renderers.Length == 0)
                    {
                        Debug.LogWarning("[GLBModelLoader] No renderers in main scene, trying all scenes...");
                        for (int i = 0; i < gltf.SceneCount; i++)
                        {
                            await gltf.InstantiateSceneAsync(_currentModel.transform, i);
                        }
                    }

                    // Normalize scale precisely so large models don't explode
                    NormalizeScale(_currentModel);

                    _currentModel.SetActive(false); // Hidden until placed

                    Debug.Log("[GLBModelLoader] Model ready for placement.");
                    OnModelLoaded?.Invoke(_currentModel);
                }
                else
                {
                    DestroyCurrentModel();
                    OnModelLoadFailed?.Invoke("Failed to instantiate GLTF scene.");
                }
            }
            else
            {
                OnModelLoadFailed?.Invoke("Failed to load GLB. Ensure it's a valid .glb file.");
            }
        }
        catch (Exception ex)
        {
            DestroyCurrentModel();
            Debug.LogError($"[GLBModelLoader] {ex.Message}\n{ex.StackTrace}");
            OnModelLoadFailed?.Invoke($"Error: {ex.Message}");
        }
    }

    private void NormalizeScale(GameObject model)
    {
        // 1. Temporarily detach and reset for accurate bounds
        Transform oldParent = model.transform.parent;
        model.transform.parent = null;
        
        Vector3 previousPos = model.transform.position;
        Quaternion previousRot = model.transform.rotation;
        
        model.transform.position = Vector3.zero;
        model.transform.rotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        model.SetActive(true); // Must be active to get bounds correctly

        // 2. Calculate bounds
        var renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            model.transform.localScale = Vector3.one * 0.1f;
        }
        else
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            if (bounds.size.magnitude < 0.0001f)
            {
                model.transform.localScale = Vector3.one * 0.1f;
            }
            else
            {
                float maxDimension = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                float scaleFactor = targetSize / maxDimension;
                model.transform.localScale = Vector3.one * scaleFactor;

                Debug.Log($"[GLBModelLoader] Normalized: Original Max={maxDimension:F3}m → Target={targetSize}m (Factor={scaleFactor:F4})");
            }
        }

        // 3. Restore
        model.transform.position = previousPos;
        model.transform.rotation = previousRot;
        model.transform.parent = oldParent;
    }

    public void DestroyCurrentModel()
    {
        if (_currentModel != null)
        {
            Destroy(_currentModel);
            _currentModel = null;
        }
    }
}
