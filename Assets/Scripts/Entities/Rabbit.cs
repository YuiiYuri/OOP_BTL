public class Rabbit : Herbivore
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 5;
        currentHealth = maxHealth;

        moveInterval = 0.45f;
        visionRange = 7;
        energy = 100;

        reproduceEnergyThreshold = 75;
        reproduceHungerLimit = 35;
        reproduceCooldown = 8f;
    }
}