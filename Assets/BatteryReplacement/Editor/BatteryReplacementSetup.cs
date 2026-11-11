using System.Linq;
using UnityEditor;
using UnityEngine;

// One-time project setup for the imported Battery Replacement scene: adds the tags it uses,
// names the two layers its thermal camera renders, and lists the scene in Build Settings.
// Only fills empty slots / missing entries, never renames existing ones, so it is safe to keep.
[InitializeOnLoad]
static class BatteryReplacementSetup
{
    const string ScenePath = "Assets/BatteryReplacement/Scenes/Atölye_DcEngine.unity";

    static readonly string[] Tags =
    {
        "Apron", "Glove", "Shoes", "Helmet", "Bolt", "Lift", "Matkap",
        "Conn1Connected", "Conn2Connected", "Conn3Connected", "Conn4Connected", "Conn5Connected",
        "Conn1Disconnected", "Conn2Disconnected", "Conn3Disconnected", "Conn4Disconnected", "Conn5Disconnected",
    };

    static readonly (int index, string name)[] Layers = { (10, "Thermal"), (11, "NormalView") };

    static BatteryReplacementSetup() => EditorApplication.delayCall += Run;

    static void Run()
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        bool changed = false;

        var tags = tagManager.FindProperty("tags");
        foreach (var tag in Tags)
        {
            bool exists = false;
            for (int i = 0; i < tags.arraySize; i++)
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) { exists = true; break; }
            if (exists) continue;
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            changed = true;
        }

        var layers = tagManager.FindProperty("layers");
        foreach (var (index, name) in Layers)
        {
            var slot = layers.GetArrayElementAtIndex(index);
            if (slot.stringValue == name) continue;
            if (!string.IsNullOrEmpty(slot.stringValue))
            {
                Debug.LogWarning($"[BatteryReplacement] Layer {index} is already '{slot.stringValue}'; the thermal camera expects '{name}' there.");
                continue;
            }
            slot.stringValue = name;
            changed = true;
        }

        if (changed)
        {
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[BatteryReplacement] Added missing tags/layers.");
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorBuildSettings.scenes.Any(s => s.path == ScenePath))
        {
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();
            Debug.Log("[BatteryReplacement] Scene added to Build Settings.");
        }
    }
}
