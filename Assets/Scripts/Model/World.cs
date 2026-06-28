using UnityEngine;

public class World
{
    public int Width { get; private set; }
    public int Height { get; private set; }

    private Cell[,] cells;

    public World(int width, int height)
    {
        Width = width;
        Height = height;
        cells = new Cell[width, height];
    }

    public void SetCell(int x, int y, Cell cell)
    {
        if (IsInside(x, y))
        {
            cells[x, y] = cell;
        }
    }

    public Cell GetCell(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return null;
        }

        return cells[x, y];
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 &&
               x < Width &&
               y >= 0 &&
               y < Height;
    }

    public bool IsWalkable(Position position)
    {
        Cell cell = GetCell(position.X, position.Y);

        return cell != null && cell.IsWalkable;
    }

    public bool CanMoveTo(Position position, Animal animal)
{
    Cell cell = GetCell(position.X, position.Y);

    if (cell == null)
    {
        return false;
    }

    if (animal == null)
    {
        return false;
    }

    if (!animal.CanEnterTerrain(cell.TerrainType))
    {
        return false;
    }

    if (cell.HasAnimal)
    {
        return false;
    }

    if (cell.Obstacle != null)
    {
        return false;
    }

    return true;
}

    public Position GetRandomWalkablePosition()
    {
        for (int i = 0; i < 1000; i++)
        {
            int x = Random.Range(0, Width);
            int y = Random.Range(0, Height);

            Position position = new Position(x, y);

            if (IsWalkable(position))
            {
                return position;
            }
        }

        return new Position(0, 0);
    }

    public Position GetRandomFreePosition()
    {
        for (int i = 0; i < 1000; i++)
        {
            int x = Random.Range(0, Width);
            int y = Random.Range(0, Height);

            Position position = new Position(x, y);
            Cell cell = GetCell(x, y);

            if (cell != null &&
                cell.IsWalkable &&
                !cell.HasAnimal &&
                !cell.HasPlant &&
                cell.Obstacle == null)
            {
                return position;
            }
        }

        return new Position(0, 0);
    }

    public void PlaceEntity(Entity entity, Position position)
    {
        Cell cell = GetCell(position.X, position.Y);

        if (cell == null || entity == null)
        {
            return;
        }

        if (entity is Animal animal)
        {
            cell.Animal = animal;
        }
        else if (entity is Plant plant)
        {
            cell.Plant = plant;
        }
        else if (entity is Obstacle obstacle)
        {
            cell.Obstacle = obstacle;
        }
    }

    public void RemoveEntity(Entity entity)
    {
        if (entity == null)
        {
            return;
        }

        Cell cell = GetCell(entity.GridPosition.X, entity.GridPosition.Y);

        if (cell == null)
        {
            return;
        }

        if (entity is Animal)
        {
            if (cell.Animal == entity)
            {
                cell.Animal = null;
            }
        }
        else if (entity is Plant)
        {
            if (cell.Plant == entity)
            {
                cell.Plant = null;
            }
        }
        else if (entity is Obstacle)
        {
            if (cell.Obstacle == entity)
            {
                cell.Obstacle = null;
            }
        }
    }

    public void MoveAnimal(Animal animal, Position oldPosition, Position newPosition)
    {
        if (animal == null)
        {
            return;
        }

        Cell oldCell = GetCell(oldPosition.X, oldPosition.Y);
        Cell newCell = GetCell(newPosition.X, newPosition.Y);

        if (oldCell != null && oldCell.Animal == animal)
        {
            oldCell.Animal = null;
        }

        if (newCell != null)
        {
            newCell.Animal = animal;
        }
    }

    public Plant GetPlantAt(Position position)
    {
        Cell cell = GetCell(position.X, position.Y);

        return cell?.Plant;
    }

    public Animal GetAnimalAt(Position position)
    {
        Cell cell = GetCell(position.X, position.Y);

        return cell?.Animal;
    }

    public TerrainType GetTerrainAt(Position position)
    {
        Cell cell = GetCell(position.X, position.Y);

        if (cell == null)
        {
            return TerrainType.Grassland;
        }

        return cell.TerrainType;
    }
    public Position GetRandomFreePositionByTerrain(params TerrainType[] allowedTerrains)
{
    for (int i = 0; i < 2000; i++)
    {
        int x = Random.Range(0, Width);
        int y = Random.Range(0, Height);

        Cell cell = GetCell(x, y);

        if (cell == null)
        {
            continue;
        }

        bool terrainAllowed = false;

        foreach (TerrainType terrain in allowedTerrains)
        {
            if (cell.TerrainType == terrain)
            {
                terrainAllowed = true;
                break;
            }
        }

        if (!terrainAllowed)
        {
            continue;
        }

        if (cell.HasAnimal || cell.HasPlant || cell.HasObstacle)
        {
            continue;
        }

        return new Position(x, y);
    }

    Debug.LogWarning("Không tìm được vị trí spawn phù hợp.");

    return new Position(0, 0);
}
}