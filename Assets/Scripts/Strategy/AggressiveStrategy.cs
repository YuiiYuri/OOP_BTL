public class AggressiveStrategy : ISurvivalStrategy
{
    public void Execute(Animal animal, World world, EntityManager entityManager)
    {
        Predator predator = entityManager.FindNearest<Predator>(
            animal.GridPosition,
            animal.VisionRange
        );

        if (predator != null)
        {
            int distance = Position.Distance(
                animal.GridPosition,
                predator.GridPosition
            );

            if (distance <= 1)
            {
                animal.SetState(AnimalState.Attack);
                predator.TakeDamage(10);
                animal.AddEnergy(20);
                animal.ReduceHunger(30);
            }
            else
            {
                animal.SetState(AnimalState.Chase);
                animal.MoveToward(predator.GridPosition, world);
            }

            return;
        }

        animal.SetState(AnimalState.Wander);
        animal.MoveRandomly(world);
    }
}