public class Tiger : Predator
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 25;
        currentHealth = maxHealth;

        moveInterval = 1.3f;
        visionRange = 7;
        energy = 100;

        reproduceEnergyThreshold = 95;
        reproduceHungerLimit = 25;
        reproduceCooldown = 25f;
    }
}