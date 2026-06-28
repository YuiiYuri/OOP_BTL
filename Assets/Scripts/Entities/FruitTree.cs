public class FruitTree : Plant
{
    protected override void Start()
    {
        base.Start();

        maxHealth = 20;
        currentHealth = maxHealth;
        nutritionValue = 25;
    }
}