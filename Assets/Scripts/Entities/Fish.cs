public class Fish : Animal
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 4;
        currentHealth = maxHealth;

        moveInterval = 0.6f;
        visionRange = 4;
        energy = 100;

        reproduceEnergyThreshold = 70;
        reproduceHungerLimit = 45;
        reproduceCooldown = 6f;

        survivalStrategy = new PassiveStrategy();
    }

    public override bool CanEnterTerrain(TerrainType terrainType)
    {
        return terrainType == TerrainType.Water;
    }
}