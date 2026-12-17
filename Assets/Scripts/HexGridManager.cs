using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif


public class HexGridManager : MonoBehaviour
{
    [Tooltip("Size of hex cells (center to vertex) in world units.")]
    public float hexSize = 11.547f;

    [Tooltip("Vertical distance between grid layers.")]
    public float layerHeight = 10f;

    private static HexGridManager instance;

    public static HexGridManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<HexGridManager>(FindObjectsInactive.Include);
                if (instance == null)
                {
                    var go = new GameObject("HexGridManager");
                    instance = go.AddComponent<HexGridManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            if (Application.isPlaying) Destroy(gameObject);
            else DestroyImmediate(gameObject);
            return;
        }
        instance = this;
    }

    public Vector3 GridToWorld(Vector3Int grid)
    {
        float x = hexSize * (Mathf.Sqrt(3f) * grid.x + Mathf.Sqrt(3f) * 0.5f * grid.y);
        float z = hexSize * (1.5f * grid.y);
        float y = grid.z * layerHeight;
        return new Vector3(x, y, z);
    }

    public Vector3Int WorldToGrid(Vector3 world)
    {
        int layer = Mathf.RoundToInt(world.y / layerHeight);

        float rFrac = (2f / 3f * world.z) / hexSize;
        float qFrac = (world.x / Mathf.Sqrt(3f) - world.z / 3f) / hexSize;

        return HexRound(qFrac, rFrac, layer);
    }

    private Vector3Int HexRound(float qF, float rF, int layer)
    {
        float sF = -qF - rF;

        int q = Mathf.RoundToInt(qF);
        int r = Mathf.RoundToInt(rF);
        int s = Mathf.RoundToInt(sF);

        float qDiff = Mathf.Abs(q - qF);
        float rDiff = Mathf.Abs(r - rF);
        float sDiff = Mathf.Abs(s - sF);

        if (qDiff > rDiff && qDiff > sDiff) q = -r - s;
        else if (rDiff > sDiff) r = -q - s;

        return new Vector3Int(q, r, layer);
    }

    public bool IsCellOccupiedByTileForDynamicLayering(Vector3Int gridPos)
    {
        Vector3 center = GridToWorld(gridPos);
        float radius = hexSize * 0.4f;

        Collider[] hits = Physics.OverlapSphere(center, radius);
        foreach (var col in hits)
        {
            if (col.gameObject.name.EndsWith("Preview")) continue;

            if (col.TryGetComponent<GridObjectData>(out var data) &&
                data.ObjectType == GridObjectType.Tile)
            {
                return true;
            }
        }
        return false;
    }

    public void PerformPlacement(
        Vector3Int gridPos,
        GameObject prefab,
        Quaternion rotation,
        Transform parent,
        float decoOffsetY)
    {
        if (prefab == null)
        {
            Debug.LogError("PerformPlacement: prefab is null.");
            return;
        }

        Vector3Int finalPos = gridPos;

        if (prefab.TryGetComponent<GridObjectData>(out var data) &&
            data.ObjectType == GridObjectType.Tile)
        {
            const int MaxUp = 10;
            for (int i = 0; i < MaxUp && IsCellOccupiedByTileForDynamicLayering(finalPos); i++)
                finalPos.z += 1;
        }

        Vector3 world = GridToWorld(finalPos);
        if (data != null && data.ObjectType == GridObjectType.Decoration)
            world.y += decoOffsetY;

        GameObject instance;

#if UNITY_EDITOR
        instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        if (instance == null)
            instance = Instantiate(prefab);
#else
        instance = Instantiate(prefab);
#endif

        if (parent != null) instance.transform.SetParent(parent);
        instance.transform.SetPositionAndRotation(world, rotation);
        instance.name = prefab.name;

#if UNITY_EDITOR
        Undo.RegisterCreatedObjectUndo(instance, $"Place {prefab.name}");
#endif
    }
}
