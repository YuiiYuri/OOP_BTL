public abstract class Predator : Animal
{
    protected override void Start()
    {
        base.Start();
        survivalStrategy = new HunterStrategy();
    }
}