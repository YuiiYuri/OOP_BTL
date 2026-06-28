using UnityEngine;

public class GrowthSystem
{
    private readonly World world;
    private readonly EntityManager entityManager;
    private readonly SeasonManager seasonManager;
    private readonly GameObject grassPrefab;

    private readonly float growthInterval;
    private readonly int growthPerTick;

    private float nextGrowthTime;

    public GrowthSystem(
        World world,
        EntityManager entityManager,
        SeasonManager seasonManager,
        GameObject grassPrefab,
        float growthInterval,
        int growthPerTick
    )
    {
        this.world = world;
        this.entityManager = entityManager;
        this.seasonManager = seasonManager;
        this.grassPrefab = grassPrefab;
        this.growthInterval = growthInterval;
        this.growthPerTick = growthPerTick;
    }

    public void Tick()
    {
        if (Time.time < nextGrowthTime)
        {
            return;
        }

        float multiplier = seasonManager.GetGrassGrowthMultiplier();
        int count = Mathf.Max(1, Mathf.RoundToInt(growthPerTick * multiplier));

        for (int i = 0; i < count; i++)
        {
            Position position = world.GetRandomFreePositionByTerrain(
                TerrainType.Grassland,
                TerrainType.Forest
            );

            SpawnHelper.SpawnEntity(
                grassPrefab,
                position,
                world,
                entityManager
            );
        }

        nextGrowthTime = Time.time + growthInterval;
    }
}