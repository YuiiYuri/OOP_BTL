public class PassiveStrategy : ISurvivalStrategy
{
    public void Execute(Animal animal, World world, EntityManager entityManager)
    {
        Predator nearestPredator = entityManager.FindNearest<Predator>(
            animal.GridPosition,
            animal.VisionRange
        );

        if (nearestPredator != null)
        {
            animal.SetState(AnimalState.Escape);
            animal.MoveAwayFrom(nearestPredator.GridPosition, world);
            return;
        }

        Plant nearestPlant = entityManager.FindNearest<Plant>(
            animal.GridPosition,
            animal.VisionRange
        );

        if (nearestPlant != null)
        {
            Cell plantCell = world.GetCell(
                nearestPlant.GridPosition.X,
                nearestPlant.GridPosition.Y
            );

            if (plantCell != null && animal.CanEnterTerrain(plantCell.TerrainType))
            {
                int distance = Position.Distance(
                    animal.GridPosition,
                    nearestPlant.GridPosition
                );

                if (distance <= 1)
                {
                    animal.SetState(AnimalState.Eat);
                    animal.AddEnergy(nearestPlant.NutritionValue);
                    animal.ReduceHunger(30);
                    nearestPlant.BeEaten();
                }
                else
                {
                    animal.SetState(AnimalState.SearchFood);
                    animal.MoveToward(nearestPlant.GridPosition, world);
                }

                return;
            }
        }

        animal.SetState(AnimalState.Wander);
        animal.MoveRandomly(world);
    }
}