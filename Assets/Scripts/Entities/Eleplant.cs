public class Elephant : Herbivore
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 50;
        currentHealth = maxHealth;

        moveInterval = 1.5f;
        visionRange = 5;
        energy = 100;

        reproduceEnergyThreshold = 95;
        reproduceHungerLimit = 25;
        reproduceCooldown = 30f;
    }

    public override bool CanEnterTerrain(TerrainType terrainType)
    {
        return terrainType == TerrainType.Grassland ||
               terrainType == TerrainType.Forest;
    }
}