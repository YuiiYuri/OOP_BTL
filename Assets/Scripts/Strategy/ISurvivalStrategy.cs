public interface ISurvivalStrategy
{
    void Execute(Animal animal, World world, EntityManager entityManager);
}