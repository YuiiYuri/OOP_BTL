public abstract class Herbivore : Animal
{
    protected override void Start()
    {
        base.Start();
        survivalStrategy = new PassiveStrategy();
    }
}