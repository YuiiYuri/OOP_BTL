public class Duck : Herbivore
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 8;
        currentHealth = maxHealth;

        moveInterval = 0.7f;
        visionRange = 5;
        energy = 100;

        reproduceEnergyThreshold = 75;
        reproduceHungerLimit = 40;
        reproduceCooldown = 10f;
    }

    public override bool CanEnterTerrain(TerrainType terrainType)
    {
        return terrainType == TerrainType.Water ||
               terrainType == TerrainType.Grassland ||
               terrainType == TerrainType.Forest;
    }
}