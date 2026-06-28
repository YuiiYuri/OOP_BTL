public class HunterStrategy : ISurvivalStrategy
{
    public void Execute(Animal animal, World world, EntityManager entityManager)
    {
        Herbivore prey = entityManager.FindNearest<Herbivore>(
            animal.GridPosition,
            animal.VisionRange
        );

        if (prey != null)
        {
            int distance = Position.Distance(
                animal.GridPosition,
                prey.GridPosition
            );

            if (distance <= 1)
            {
                animal.SetState(AnimalState.Attack);
                prey.TakeDamage(5);
                animal.AddEnergy(20);
                animal.ReduceHunger(40);
            }
            else
            {
                animal.SetState(AnimalState.Chase);
                animal.MoveToward(prey.GridPosition, world);
            }

            return;
        }

        animal.SetState(AnimalState.Wander);
        animal.MoveRandomly(world);
    }
}