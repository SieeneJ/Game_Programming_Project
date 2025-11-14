using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapBoundsDebugger : MonoBehaviour
{
    public Tilemap tilemap;

    void Start()
    {
        if (tilemap == null)
        {
            Debug.LogError("Assign Tilemap in inspector.");
            return;
        }

        BoundsInt cellBounds = tilemap.cellBounds;
        Vector3 minWorld = tilemap.CellToWorld(cellBounds.min);
        Vector3 maxWorld = tilemap.CellToWorld(cellBounds.max);

        Debug.Log($"Tilemap Min Bounds: {minWorld}");
        Debug.Log($"Tilemap Max Bounds: {maxWorld}");
    }
}