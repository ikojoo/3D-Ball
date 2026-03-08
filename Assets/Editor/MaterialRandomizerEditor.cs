#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// Benutzerdefinierter Inspector für MaterialRandomizer
/// </summary>
[CustomEditor(typeof(MaterialRandomizer))]
public class MaterialRandomizerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        MaterialRandomizer randomizer = (MaterialRandomizer)target;

        if (GUILayout.Button("Zufälliges Material anwenden"))
        {
            randomizer.ApplyRandomMaterial();
        }
    }
}
#endif