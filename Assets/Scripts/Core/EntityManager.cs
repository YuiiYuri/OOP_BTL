using System.Collections.Generic;

public class EntityManager
{
    private readonly List<Entity> entities = new List<Entity>();
    private readonly World world;

    public IReadOnlyList<Entity> Entities => entities;

    public EntityManager(World world)
    {
        this.world = world;
    }

    public void Add(Entity entity)
    {
        if (entity == null || entities.Contains(entity))
        {
            return;
        }

        entities.Add(entity);
        entity.OnEntityDied += HandleEntityDied;
    }

    public void Remove(Entity entity)
    {
        if (entity == null)
        {
            return;
        }

        entity.OnEntityDied -= HandleEntityDied;
        entities.Remove(entity);
    }

    private void HandleEntityDied(Entity entity)
    {
        world.RemoveEntity(entity);
        Remove(entity);
    }

    public void TickAll(World world)
    {
        Entity[] snapshot = GetEntitySnapshot();

        foreach (Entity entity in snapshot)
        {
            if (entity != null && entity.IsAlive)
            {
                entity.Tick(world, this);
            }
        }

        entities.RemoveAll(entity => entity == null || !entity.IsAlive);
    }

    public Entity[] GetEntitySnapshot()
    {
        return entities.ToArray();
    }

    public T FindNearest<T>(Position fromPosition, int range) where T : Entity
    {
        T nearest = null;
        int nearestDistance = int.MaxValue;

        foreach (Entity entity in entities)
        {
            if (entity == null || !entity.IsAlive)
            {
                continue;
            }

            if (entity is not T target)
            {
                continue;
            }

            int distance = Position.Distance(fromPosition, target.GridPosition);

            if (distance <= range && distance < nearestDistance)
            {
                nearest = target;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
}