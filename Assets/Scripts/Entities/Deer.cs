public class Deer : Herbivore
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 12;
        currentHealth = maxHealth;

        moveInterval = 0.8f;
        visionRange = 6;
        energy = 100;

        reproduceEnergyThreshold = 85;
        reproduceHungerLimit = 35;
        reproduceCooldown = 14f;
    }
}