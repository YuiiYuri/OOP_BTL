using UnityEngine;

public static class SpawnHelper
{
    public static Entity SpawnEntity(
        GameObject prefab,
        Position position,
        World world,
        EntityManager entityManager
    )
    {
        if (prefab == null || world == null || entityManager == null)
        {
            return null;
        }

        GameObject obj = Object.Instantiate(
            prefab,
            position.ToWorldPosition(),
            Quaternion.identity
        );

        obj.name = prefab.name;

        Entity entity = obj.GetComponent<Entity>();

        if (entity == null)
        {
            return null;
        }

        entity.Initialize(position);
        entityManager.Add(entity);
        world.PlaceEntity(entity, position);

        return entity;
    }
}