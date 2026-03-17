#if UNITY_ANDROID
using UnityEditor.Android;
using System.IO;
using System.Xml;

/// <summary>
/// Build hook that injects the FilePickerActivity entry into
/// the auto-generated AndroidManifest.xml during the build process.
/// This avoids needing a custom AndroidManifest.xml in Plugins/Android.
/// </summary>
public class ManifestInjector : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 0;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");

        if (!File.Exists(manifestPath))
        {
            UnityEngine.Debug.LogError("[ManifestInjector] AndroidManifest.xml not found at: " + manifestPath);
            return;
        }

        var doc = new XmlDocument();
        doc.Load(manifestPath);

        var nsManager = new XmlNamespaceManager(doc.NameTable);
        nsManager.AddNamespace("android", "http://schemas.android.com/apk/res/android");

        // Check if our activity is already registered
        var existingNode = doc.SelectSingleNode(
            "//application/activity[@android:name='com.arviewer.FilePickerActivity']",
            nsManager);

        if (existingNode != null)
        {
            UnityEngine.Debug.Log("[ManifestInjector] FilePickerActivity already in manifest.");
            return;
        }

        // Find <application> node
        var applicationNode = doc.SelectSingleNode("//application");
        if (applicationNode == null)
        {
            UnityEngine.Debug.LogError("[ManifestInjector] <application> node not found in manifest.");
            return;
        }

        // Create <activity> element
        var activityNode = doc.CreateElement("activity");
        activityNode.SetAttribute("name", "http://schemas.android.com/apk/res/android",
            "com.arviewer.FilePickerActivity");
        activityNode.SetAttribute("theme", "http://schemas.android.com/apk/res/android",
            "@android:style/Theme.Translucent.NoTitleBar");
        activityNode.SetAttribute("exported", "http://schemas.android.com/apk/res/android",
            "false");

        applicationNode.AppendChild(activityNode);
        doc.Save(manifestPath);

        UnityEngine.Debug.Log("[ManifestInjector] FilePickerActivity added to manifest.");
    }
}
#endif
