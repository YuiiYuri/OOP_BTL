using UnityEngine;

public static class WorldFactory
{
    public static World CreateDefaultWorld(int width, int height)
    {
        World world = new World(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                TerrainType terrain = GenerateTerrainByNoise(x, y);
                RegionType region = RegionType.Normal;

                Cell cell = new Cell(new Position(x, y), terrain, region);
                world.SetCell(x, y, cell);
            }
        }

        return world;
    }

    private static TerrainType GenerateTerrainByNoise(int x, int y)
    {
        float scale = 0.12f;
        float noise = Mathf.PerlinNoise(x * scale, y * scale);

        if (noise < 0.25f) return TerrainType.Water;
        if (noise < 0.35f) return TerrainType.Sand;
        if (noise < 0.55f) return TerrainType.Grassland;
        if (noise < 0.78f) return TerrainType.Forest;

        return TerrainType.Mountain;
    }
}