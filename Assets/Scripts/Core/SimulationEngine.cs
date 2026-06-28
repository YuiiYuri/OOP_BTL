using UnityEngine;

public class SimulationEngine : MonoBehaviour
{
    [Header("World")]
    [SerializeField] private int worldWidth = 30;
    [SerializeField] private int worldHeight = 20;

    [Header("Prefabs - Plants")]
    [SerializeField] private GameObject grassPrefab;
    [SerializeField] private GameObject fruitTreePrefab;

    [Header("Prefabs - Animals")]
    [SerializeField] private GameObject rabbitPrefab;
    [SerializeField] private GameObject deerPrefab;
    [SerializeField] private GameObject duckPrefab;
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private GameObject wolfPrefab;
    [SerializeField] private GameObject tigerPrefab;
    [SerializeField] private GameObject elephantPrefab;
    [SerializeField] private GameObject hunterPrefab;

    [Header("View")]
    [SerializeField] private TerrainRenderer terrainRenderer;
    [SerializeField] private SimulationHUD simulationHUD;

    [Header("Growth")]
    [SerializeField] private float grassGrowthInterval = 2f;
    [SerializeField] private int grassGrowthPerTick = 2;

    [Header("Reproduction")]
    [SerializeField] private float reproductionCheckInterval = 3f;
    [SerializeField] private int maxRabbitCount = 40;
    [SerializeField] private int maxDeerCount = 25;
    [SerializeField] private int maxDuckCount = 25;
    [SerializeField] private int maxFishCount = 35;
    [SerializeField] private int maxWolfCount = 10;
    [SerializeField] private int maxTigerCount = 5;
    [SerializeField] private int maxElephantCount = 6;

    private World world;
    private EntityManager entityManager;
    private TimeManager timeManager;
    private SeasonManager seasonManager;

    private GrowthSystem growthSystem;
    private ReproductionSystem reproductionSystem;

    private void Start()
    {
        InitializeSystems();
        RenderWorld();
        SpawnInitialEntities();
    }

    private void Update()
    {
        timeManager.Tick();
        seasonManager.Tick(timeManager);

        entityManager.TickAll(world);

        growthSystem.Tick();
        reproductionSystem.Tick();

        if (simulationHUD != null)
        {
            simulationHUD.UpdateInfo(
                entityManager,
                timeManager,
                seasonManager
            );
        }
    }

    private void InitializeSystems()
    {
        world = WorldFactory.CreateDefaultWorld(worldWidth, worldHeight);
        entityManager = new EntityManager(world);

        timeManager = new TimeManager();
        seasonManager = new SeasonManager(daysPerSeason: 5);

        growthSystem = new GrowthSystem(
            world,
            entityManager,
            seasonManager,
            grassPrefab,
            grassGrowthInterval,
            grassGrowthPerTick
        );

        reproductionSystem = new ReproductionSystem(
            world,
            entityManager,
            rabbitPrefab,
            deerPrefab,
            duckPrefab,
            fishPrefab,
            wolfPrefab,
            tigerPrefab,
            elephantPrefab,
            reproductionCheckInterval,
            maxRabbitCount,
            maxDeerCount,
            maxDuckCount,
            maxFishCount,
            maxWolfCount,
            maxTigerCount,
            maxElephantCount
        );
    }

    private void RenderWorld()
    {
        if (terrainRenderer != null)
        {
            terrainRenderer.Render(world);
        }
    }

    private void SpawnInitialEntities()
    {
        SpawnMany(grassPrefab, 60, TerrainType.Grassland, TerrainType.Forest);
        SpawnMany(fruitTreePrefab, 8, TerrainType.Grassland, TerrainType.Forest);

        SpawnMany(rabbitPrefab, 15, TerrainType.Grassland, TerrainType.Forest);
        SpawnMany(deerPrefab, 8, TerrainType.Grassland, TerrainType.Forest);
        SpawnMany(duckPrefab, 6, TerrainType.Grassland, TerrainType.Water);
        SpawnMany(fishPrefab, 12, TerrainType.Water);
        SpawnMany(elephantPrefab, 2, TerrainType.Grassland, TerrainType.Forest);

        SpawnMany(wolfPrefab, 3, TerrainType.Forest, TerrainType.Grassland);
        SpawnMany(tigerPrefab, 1, TerrainType.Forest);
        SpawnMany(hunterPrefab, 1, TerrainType.Grassland, TerrainType.Forest, TerrainType.Sand);
    }

    private void SpawnMany(
        GameObject prefab,
        int count,
        params TerrainType[] allowedTerrains
    )
    {
        if (prefab == null)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Position position = world.GetRandomFreePositionByTerrain(
                allowedTerrains
            );

            SpawnHelper.SpawnEntity(
                prefab,
                position,
                world,
                entityManager
            );
        }
    }
}