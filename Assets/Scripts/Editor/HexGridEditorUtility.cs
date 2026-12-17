using UnityEngine;
using UnityEditor;

public static class HexGridEditorUtility
{
    public static HexGridManager FindManagerInScene()
    {
        return Object.FindFirstObjectByType<HexGridManager>(FindObjectsInactive.Include);
    }

    public static HexGridManager DrawGridManagerInfoSection(HexGridManager currentManagerInWindow)
    {
        HexGridManager manager = currentManagerInWindow ?? FindManagerInScene();

        EditorGUILayout.LabelField("Grid Manager Status & Info", EditorStyles.boldLabel);

        if (manager == null)
        {
            EditorGUILayout.HelpBox("No HexGridManager found. This tool needs one.", MessageType.Warning);

            if (GUILayout.Button("Create New HexGridManager"))
            {
                GameObject go = new GameObject("HexGridManager");
                manager = go.AddComponent<HexGridManager>();
                Undo.RegisterCreatedObjectUndo(go, "Create HexGridManager");
                Selection.activeObject = go;
                EditorGUIUtility.PingObject(go);
            }
        }
        else
        {
            EditorGUILayout.ObjectField("Active Manager:", manager, typeof(HexGridManager), true);

            SerializedObject so = new SerializedObject(manager);
            EditorGUILayout.PropertyField(so.FindProperty(nameof(HexGridManager.hexSize)));
            EditorGUILayout.PropertyField(so.FindProperty(nameof(HexGridManager.layerHeight)));

            if (so.ApplyModifiedProperties() && !Application.isPlaying)
            {
                EditorUtility.SetDirty(manager);
            }
        }

        EditorGUILayout.Space();
        return manager;
    }
}
