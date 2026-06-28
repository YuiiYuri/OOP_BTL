public class Hunter : Animal
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 20;
        currentHealth = maxHealth;

        moveInterval = 1f;
        visionRange = 8;
        energy = 100;

        survivalStrategy = new AggressiveStrategy();
    }

    public override bool CanEnterTerrain(TerrainType terrainType)
    {
        return terrainType == TerrainType.Grassland ||
               terrainType == TerrainType.Forest ||
               terrainType == TerrainType.Sand;
    }
}