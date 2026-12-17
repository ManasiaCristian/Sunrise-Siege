using UnityEngine;

public enum GridObjectType
{
    Tile,
    Decoration
}

public class GridObjectData : MonoBehaviour
{
    public GridObjectType ObjectType = GridObjectType.Tile;

    public float DefaultHeightOffset = 0f;
}
