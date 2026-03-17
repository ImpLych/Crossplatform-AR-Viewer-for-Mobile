using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Native file picker for Android. Launches FilePickerActivity which
/// handles both file picking AND copying to local storage in Java.
/// Receives the local file path via UnitySendMessage callback.
/// </summary>
public class NativeFilePicker : MonoBehaviour
{
    /// <summary>Fired with the local file path after a file is picked and copied.</summary>
    public event Action<string> OnFilePicked;

    /// <summary>Fired when the user cancels or an error occurs.</summary>
    public event Action<string> OnPickCancelled;

    /// <summary>
    /// Opens the Android file picker to select a .glb file.
    /// </summary>
    public void PickGLBFile()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                var intent = new AndroidJavaObject(
                    "android.content.Intent",
                    currentActivity,
                    new AndroidJavaClass("com.arviewer.FilePickerActivity"));

                currentActivity.Call("startActivity", intent);
                Debug.Log("[NativeFilePicker] FilePickerActivity launched.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NativeFilePicker] Failed to launch picker: {ex.Message}");
            OnPickCancelled?.Invoke($"Failed to open file picker: {ex.Message}");
        }
#elif UNITY_EDITOR
        string testPath = Path.Combine(Application.streamingAssetsPath, "test_model.glb");
        if (File.Exists(testPath))
        {
            OnFilePicked?.Invoke(testPath);
        }
        else
        {
            Debug.Log("[NativeFilePicker] Editor mode — place a 'test_model.glb' in StreamingAssets.");
            OnPickCancelled?.Invoke("No test model found in StreamingAssets (Editor mode).");
        }
#else
        OnPickCancelled?.Invoke("File picker is only supported on Android.");
#endif
    }

    /// <summary>
    /// Called by FilePickerActivity.java via reflection → UnityPlayer.UnitySendMessage.
    /// Receives either a local file path or "ERROR:..." or empty string (cancelled).
    /// The GameObject hosting this script must be named "AppManager".
    /// </summary>
    public void OnFilePickerResult(string result)
    {
        Debug.Log($"[NativeFilePicker] Received result: {result}");

        if (string.IsNullOrEmpty(result))
        {
            OnPickCancelled?.Invoke("File selection was cancelled.");
            return;
        }

        if (result.StartsWith("ERROR:"))
        {
            string error = result.Substring(6);
            Debug.LogError($"[NativeFilePicker] Java-side error: {error}");
            OnPickCancelled?.Invoke(error);
            return;
        }

        // result is a local file path — verify it exists
        if (File.Exists(result))
        {
            Debug.Log($"[NativeFilePicker] File ready at: {result} ({new FileInfo(result).Length} bytes)");
            OnFilePicked?.Invoke(result);
        }
        else
        {
            Debug.LogError($"[NativeFilePicker] File not found: {result}");
            OnPickCancelled?.Invoke("Copied file not found on disk.");
        }
    }
}