public class ScaredStrategy : ISurvivalStrategy
{
    public void Execute(Animal animal, World world, EntityManager entityManager)
    {
        Predator predator = entityManager.FindNearest<Predator>(
            animal.GridPosition,
            animal.VisionRange
        );

        if (predator != null)
        {
            animal.SetState(AnimalState.Escape);
            animal.MoveAwayFrom(predator.GridPosition, world);
            return;
        }

        animal.SetState(AnimalState.Wander);
        animal.MoveRandomly(world);
    }
}