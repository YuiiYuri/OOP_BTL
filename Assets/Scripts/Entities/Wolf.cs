public class Wolf : Predator
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 15;
        currentHealth = maxHealth;

        moveInterval = 1.1f;
        visionRange = 5;
        energy = 100;

        reproduceEnergyThreshold = 90;
        reproduceHungerLimit = 30;
        reproduceCooldown = 18f;
    }
}