using UnityEngine;

public abstract class Animal : Entity
{
    [Header("Animal Stats")]
    [SerializeField] protected float moveInterval = 1f;
    [SerializeField] protected int energy = 100;
    [SerializeField] protected int visionRange = 6;

    [Header("Hunger")]
    [SerializeField] protected int hunger = 0;
    [SerializeField] protected int maxHunger = 100;
    [SerializeField] protected int hungerIncreasePerAction = 2;
    [SerializeField] protected int starvationDamage = 1;

    [Header("Reproduction")]
    [SerializeField] protected int reproduceEnergyThreshold = 80;
    [SerializeField] protected int reproduceHungerLimit = 40;
    [SerializeField] protected float reproduceCooldown = 10f;

    protected float nextMoveTime;
    protected float nextReproduceTime;
    protected ISurvivalStrategy survivalStrategy;

    public int Energy => energy;
    public int VisionRange => visionRange;
    public int Hunger => hunger;
    public AnimalState CurrentState { get; protected set; } = AnimalState.Idle;

    public override void Tick(World world, EntityManager entityManager)
    {
        if (!IsAlive)
        {
            CurrentState = AnimalState.Dead;
            return;
        }

        if (Time.time >= nextMoveTime)
        {
            IncreaseHunger();

            if (hunger >= maxHunger)
            {
                TakeDamage(starvationDamage);
            }

            survivalStrategy?.Execute(this, world, entityManager);

            energy--;

            nextMoveTime = Time.time + moveInterval;
        }

        if (energy <= 0)
        {
            Die();
        }
    }

    public void AddEnergy(int amount)
    {
        energy = Mathf.Min(energy + amount, 100);
    }

    public void ReduceHunger(int amount)
    {
        hunger = Mathf.Max(hunger - amount, 0);
    }

    public void IncreaseHunger()
    {
        hunger = Mathf.Min(hunger + hungerIncreasePerAction, maxHunger);
    }

    public void SetState(AnimalState state)
    {
        CurrentState = state;
    }

    public bool CanReproduce()
    {
        return IsAlive &&
               energy >= reproduceEnergyThreshold &&
               hunger <= reproduceHungerLimit &&
               Time.time >= nextReproduceTime;
    }

    public void AfterReproduce()
    {
        SetState(AnimalState.Reproduce);

        energy = Mathf.Max(energy - 40, 0);
        hunger = Mathf.Min(hunger + 20, maxHunger);

        nextReproduceTime = Time.time + reproduceCooldown;
    }

    public virtual void MoveRandomly(World world)
    {
        Position[] directions =
        {
            new Position(0, 1),
            new Position(0, -1),
            new Position(1, 0),
            new Position(-1, 0)
        };

        Position direction = directions[Random.Range(0, directions.Length)];

        Position nextPosition = new Position(
            GridPosition.X + direction.X,
            GridPosition.Y + direction.Y
        );

        bool moved = TryMoveTo(nextPosition, world);

        if (!moved)
        {
            SetState(AnimalState.Idle);
        }
    }

    public void MoveToward(Position target, World world)
    {
        int dx = target.X - GridPosition.X;
        int dy = target.Y - GridPosition.Y;

        Position nextPosition;

        if (Mathf.Abs(dx) > Mathf.Abs(dy))
        {
            nextPosition = new Position(
                GridPosition.X + Mathf.Clamp(dx, -1, 1),
                GridPosition.Y
            );
        }
        else
        {
            nextPosition = new Position(
                GridPosition.X,
                GridPosition.Y + Mathf.Clamp(dy, -1, 1)
            );
        }

        bool moved = TryMoveTo(nextPosition, world);

        if (!moved)
        {
            MoveRandomly(world);
        }
    }

    public void MoveAwayFrom(Position threat, World world)
    {
        int dx = GridPosition.X - threat.X;
        int dy = GridPosition.Y - threat.Y;

        Position nextPosition;

        if (Mathf.Abs(dx) > Mathf.Abs(dy))
        {
            nextPosition = new Position(
                GridPosition.X + Mathf.Clamp(dx, -1, 1),
                GridPosition.Y
            );
        }
        else
        {
            nextPosition = new Position(
                GridPosition.X,
                GridPosition.Y + Mathf.Clamp(dy, -1, 1)
            );
        }

        bool moved = TryMoveTo(nextPosition, world);

        if (!moved)
        {
            MoveRandomly(world);
        }
    }

    protected bool TryMoveTo(Position nextPosition, World world)
    {
        Cell cell = world.GetCell(nextPosition.X, nextPosition.Y);

        if (cell == null)
        {
            return false;
        }

        if (!CanEnterTerrain(cell.TerrainType))
        {
            return false;
        }

        if (cell.HasAnimal || cell.HasObstacle)
        {
            return false;
        }

        Position oldPosition = GridPosition;

        GridPosition = nextPosition;
        transform.position = nextPosition.ToWorldPosition();

        world.MoveAnimal(this, oldPosition, nextPosition);

        return true;
    }

    public virtual bool CanEnterTerrain(TerrainType terrain)
    {
        return terrain != TerrainType.Water &&
               terrain != TerrainType.Mountain;
    }

    protected override void Die()
    {
        CurrentState = AnimalState.Dead;
        base.Die();
    }
}