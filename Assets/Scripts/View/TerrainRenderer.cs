using UnityEngine;
using UnityEngine.Tilemaps;

public class TerrainRenderer : MonoBehaviour
{
    [Header("Tilemap")]
    [SerializeField] private Tilemap terrainTilemap;

    [Header("Terrain Tiles")]
    [SerializeField] private TileBase grasslandTile;
    [SerializeField] private TileBase forestTile;
    [SerializeField] private TileBase waterTile;
    [SerializeField] private TileBase mountainTile;
    [SerializeField] private TileBase sandTile;

    public void Render(World world)
    {
        if (terrainTilemap == null)
        {
            Debug.LogWarning("TerrainTilemap chưa được gán.");
            return;
        }

        terrainTilemap.ClearAllTiles();

        for (int x = 0; x < world.Width; x++)
        {
            for (int y = 0; y < world.Height; y++)
            {
                Cell cell = world.GetCell(x, y);

                if (cell == null)
                {
                    continue;
                }

                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                terrainTilemap.SetTile(tilePosition, GetTile(cell.TerrainType));
            }
        }
    }

    private TileBase GetTile(TerrainType terrainType)
    {
        switch (terrainType)
        {
            case TerrainType.Forest:
                return forestTile;

            case TerrainType.Water:
                return waterTile;

            case TerrainType.Mountain:
                return mountainTile;

            case TerrainType.Sand:
                return sandTile;

            default:
                return grasslandTile;
        }
    }
}