using UnityEngine;

public class ReproductionSystem
{
    private readonly World world;
    private readonly EntityManager entityManager;

    private readonly GameObject rabbitPrefab;
    private readonly GameObject deerPrefab;
    private readonly GameObject duckPrefab;
    private readonly GameObject fishPrefab;
    private readonly GameObject wolfPrefab;
    private readonly GameObject tigerPrefab;
    private readonly GameObject elephantPrefab;

    private readonly float checkInterval;

    private readonly int maxRabbitCount;
    private readonly int maxDeerCount;
    private readonly int maxDuckCount;
    private readonly int maxFishCount;
    private readonly int maxWolfCount;
    private readonly int maxTigerCount;
    private readonly int maxElephantCount;

    private float nextCheckTime;

    public ReproductionSystem(
        World world,
        EntityManager entityManager,
        GameObject rabbitPrefab,
        GameObject deerPrefab,
        GameObject duckPrefab,
        GameObject fishPrefab,
        GameObject wolfPrefab,
        GameObject tigerPrefab,
        GameObject elephantPrefab,
        float checkInterval,
        int maxRabbitCount,
        int maxDeerCount,
        int maxDuckCount,
        int maxFishCount,
        int maxWolfCount,
        int maxTigerCount,
        int maxElephantCount
    )
    {
        this.world = world;
        this.entityManager = entityManager;

        this.rabbitPrefab = rabbitPrefab;
        this.deerPrefab = deerPrefab;
        this.duckPrefab = duckPrefab;
        this.fishPrefab = fishPrefab;
        this.wolfPrefab = wolfPrefab;
        this.tigerPrefab = tigerPrefab;
        this.elephantPrefab = elephantPrefab;

        this.checkInterval = checkInterval;

        this.maxRabbitCount = maxRabbitCount;
        this.maxDeerCount = maxDeerCount;
        this.maxDuckCount = maxDuckCount;
        this.maxFishCount = maxFishCount;
        this.maxWolfCount = maxWolfCount;
        this.maxTigerCount = maxTigerCount;
        this.maxElephantCount = maxElephantCount;
    }

    public void Tick()
    {
        if (Time.time < nextCheckTime)
        {
            return;
        }

        nextCheckTime = Time.time + checkInterval;

        Entity[] snapshot = entityManager.GetEntitySnapshot();

        foreach (Entity entity in snapshot)
        {
            if (entity == null || !entity.IsAlive)
            {
                continue;
            }

            if (entity is Rabbit rabbit &&
                rabbit.CanReproduce() &&
                CountEntities<Rabbit>() < maxRabbitCount)
            {
                TrySpawnChildNear(rabbit, rabbitPrefab);
                rabbit.AfterReproduce();
            }
            else if (entity is Deer deer &&
                     deer.CanReproduce() &&
                     CountEntities<Deer>() < maxDeerCount)
            {
                TrySpawnChildNear(deer, deerPrefab);
                deer.AfterReproduce();
            }
            else if (entity is Duck duck &&
                     duck.CanReproduce() &&
                     CountEntities<Duck>() < maxDuckCount)
            {
                TrySpawnChildNear(duck, duckPrefab);
                duck.AfterReproduce();
            }
            else if (entity is Fish fish &&
                     fish.CanReproduce() &&
                     CountEntities<Fish>() < maxFishCount)
            {
                TrySpawnChildNear(fish, fishPrefab);
                fish.AfterReproduce();
            }
            else if (entity is Wolf wolf &&
                     wolf.CanReproduce() &&
                     CountEntities<Wolf>() < maxWolfCount)
            {
                TrySpawnChildNear(wolf, wolfPrefab);
                wolf.AfterReproduce();
            }
            else if (entity is Tiger tiger &&
                     tiger.CanReproduce() &&
                     CountEntities<Tiger>() < maxTigerCount)
            {
                TrySpawnChildNear(tiger, tigerPrefab);
                tiger.AfterReproduce();
            }
            else if (entity is Elephant elephant &&
                     elephant.CanReproduce() &&
                     CountEntities<Elephant>() < maxElephantCount)
            {
                TrySpawnChildNear(elephant, elephantPrefab);
                elephant.AfterReproduce();
            }
        }
    }

    private void TrySpawnChildNear(Animal parent, GameObject prefab)
    {
        if (prefab == null)
        {
            return;
        }

        Position[] directions =
        {
            new Position(0, 1),
            new Position(0, -1),
            new Position(1, 0),
            new Position(-1, 0),
            new Position(1, 1),
            new Position(1, -1),
            new Position(-1, 1),
            new Position(-1, -1)
        };

        foreach (Position direction in directions)
        {
            Position childPosition = new Position(
                parent.GridPosition.X + direction.X,
                parent.GridPosition.Y + direction.Y
            );

            Cell cell = world.GetCell(childPosition.X, childPosition.Y);

            if (cell == null)
            {
                continue;
            }

            if (cell.HasAnimal || cell.HasObstacle)
            {
                continue;
            }

            if (!parent.CanEnterTerrain(cell.TerrainType))
            {
                continue;
            }

            SpawnHelper.SpawnEntity(
                prefab,
                childPosition,
                world,
                entityManager
            );

            return;
        }
    }

    private int CountEntities<T>() where T : Entity
    {
        int count = 0;
        Entity[] snapshot = entityManager.GetEntitySnapshot();

        foreach (Entity entity in snapshot)
        {
            if (entity is T && entity.IsAlive)
            {
                count++;
            }
        }

        return count;
    }
}