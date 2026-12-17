using UnityEngine;
using UnityEditor;

public static class HexTilePlacement
{
    private static GameObject preview;
    private static HexGridManager grid;

    public static void Cleanup() => DestroyPreview();
    public static void HandleSceneGUI(
        Event e,
        HexGridManager manager,
        GameObject prefab,
        bool placementActive,
        int baseLayer,
        float decoOffsetY,
        float rotationY,
        Transform parentForNew)
    {
        grid = manager;
        if (grid == null) { DestroyPreview(); return; }

        if (!placementActive) { DestroyPreview(); return; }

        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, baseLayer * grid.layerHeight, 0f));

        if (!plane.Raycast(ray, out float dist))
        {
            DestroyPreview();
            return;
        }

        Vector3 worldHit = ray.GetPoint(dist);
        Vector3Int gridPos = grid.WorldToGrid(worldHit);
        gridPos.z = baseLayer;

        UpdatePreview(prefab, gridPos, rotationY, decoOffsetY);

        if (e.type == EventType.MouseDown && e.button == 0 && e.modifiers == EventModifiers.None && prefab != null)
        {
            grid.PerformPlacement(gridPos, prefab, Quaternion.Euler(0f, rotationY, 0f), parentForNew, decoOffsetY);
            e.Use();
        }

        if (placementActive && (e.isMouse || e.type == EventType.MouseMove))
            SceneView.RepaintAll();
    }

    private static void UpdatePreview(GameObject prefab, Vector3Int gridPos, float rotY, float decoOffsetY)
    {
        if (prefab == null) { DestroyPreview(); return; }

        Vector3Int pos = gridPos;
        if (prefab.TryGetComponent<GridObjectData>(out GridObjectData data) && data.ObjectType == GridObjectType.Tile)
        {
            const int MaxUp = 5;
            for (int i = 0; i < MaxUp && grid.IsCellOccupiedByTileForDynamicLayering(pos); i++)
                pos.z += 1;
        }

        string requiredName = prefab.name + "preview";
        if (preview == null || preview.name != requiredName)
        {
            DestroyPreview();
            preview = Object.Instantiate(prefab);
            preview.name = requiredName;
            preview.hideFlags = HideFlags.HideAndDontSave;

            Collider[] cols = preview.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < cols.Length; i++) cols[i].enabled = false;
        }

        Vector3 world = grid.GridToWorld(pos);
        if (data != null && data.ObjectType == GridObjectType.Decoration) world.y += decoOffsetY;

        preview.transform.SetPositionAndRotation(world, Quaternion.Euler(0f, rotY, 0f));
        preview.SetActive(true);
    }

    private static void DestroyPreview()
    {
        if (preview != null)
        {
            Object.DestroyImmediate(preview);
            preview = null;
        }
    }
}
