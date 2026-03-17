using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

[InitializeOnLoad]
public class IncludeShaders
{
    static IncludeShaders()
    {
        EditorApplication.delayCall += EnsureShadersIncluded;
    }

    static void EnsureShadersIncluded()
    {
        var graphicsSettings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
        if (graphicsSettings == null) return;
        
        SerializedObject serializedObject = new SerializedObject(graphicsSettings);
        SerializedProperty arrayProp = serializedObject.FindProperty("m_AlwaysIncludedShaders");

        if (arrayProp == null) return;

        // Add glTFast and standard fallback shaders
        string[] shadersToAdd = {
            "Mobile/Diffuse",
            "Standard",
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Simple Lit",
            "glTF/PbrMetallicRoughness",
            "glTF/PbrSpecularGlossiness",
            "glTF/Unlit"
        };

        bool modified = false;

        foreach (string shaderName in shadersToAdd)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) continue;

            bool alreadyIncluded = false;
            for (int i = 0; i < arrayProp.arraySize; i++)
            {
                var element = arrayProp.GetArrayElementAtIndex(i);
                if (element.objectReferenceValue == shader)
                {
                    alreadyIncluded = true;
                    break;
                }
            }

            if (!alreadyIncluded)
            {
                arrayProp.InsertArrayElementAtIndex(arrayProp.arraySize);
                arrayProp.GetArrayElementAtIndex(arrayProp.arraySize - 1).objectReferenceValue = shader;
                modified = true;
                Debug.Log($"[IncludeShaders] Permanently added '{shaderName}' to Always Included Shaders to prevent pink models on Android.");
            }
        }

        if (modified)
        {
            serializedObject.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
    }
}
