using UnityEngine;
using UnityEditor;

public static class HexPaletteEditor
{
    public static void DrawButtonsForPalette(SerializedProperty prefabArrayProperty, ref int selectedIndex)
    {
        if (!prefabArrayProperty.isArray || prefabArrayProperty.arraySize == 0) return;
        if (selectedIndex >= prefabArrayProperty.arraySize) selectedIndex = -1;

        const int ButtonSize = 70;
        const int Padding = 4;

        float viewWidth = EditorGUIUtility.currentViewWidth - 30f;
        int columns = Mathf.Max(1, Mathf.FloorToInt(viewWidth / (ButtonSize + Padding)));

        EditorGUILayout.Space(2);
        EditorGUILayout.BeginVertical();

        for (int i = 0; i < prefabArrayProperty.arraySize; i++)
        {
            if (i % columns == 0)
            {
                if (i > 0) EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal();
            }

            GameObject prefab = prefabArrayProperty.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
            Texture2D preview = GetPreviewTexture(prefab);
            GUIContent content = new GUIContent(preview, prefab != null ? prefab.name : "Empty");

            Color original = GUI.backgroundColor;
            if (i == selectedIndex) GUI.backgroundColor = Color.Lerp(Color.cyan, original, 0.4f);

            if (GUILayout.Button(content, GUILayout.Width(ButtonSize), GUILayout.Height(ButtonSize)))
            {
                selectedIndex = (selectedIndex == i) ? -1 : i;
                GUI.FocusControl(null);
            }

            GUI.backgroundColor = original;

            bool lastInRow = (i + 1) % columns == 0;
            bool lastOverall = (i + 1) == prefabArrayProperty.arraySize;
            if (!lastInRow && !lastOverall) GUILayout.Space(Padding);
        }

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private static Texture2D GetPreviewTexture(GameObject prefab)
    {
        if (prefab == null) return EditorGUIUtility.IconContent("GameObject Icon").image as Texture2D;

        Texture2D tex = AssetPreview.GetAssetPreview(prefab);
        if (tex == null) tex = AssetPreview.GetMiniThumbnail(prefab);
        if (tex == null) tex = EditorGUIUtility.IconContent("Prefab Icon").image as Texture2D;
        return tex;
    }
}
