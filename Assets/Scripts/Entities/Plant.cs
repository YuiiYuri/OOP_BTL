public abstract class Plant : Entity
{
    protected int nutritionValue = 5;

    public int NutritionValue => nutritionValue;

    public virtual void BeEaten()
    {
        Die();
    }
}