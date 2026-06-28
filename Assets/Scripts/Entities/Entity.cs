using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    [Header("Entity Stats")]
    [SerializeField] protected int maxHealth = 10;

    protected int currentHealth;

    public Position GridPosition { get; protected set; }

    public bool IsAlive { get; protected set; } = true;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public System.Action<Entity> OnEntityDied;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public virtual void Initialize(Position position)
    {
        GridPosition = position;
        transform.position = position.ToWorldPosition();
        IsAlive = true;
        currentHealth = maxHealth;
    }

    public virtual void Tick(World world, EntityManager entityManager)
    {
        // Lớp con sẽ override nếu cần hành vi riêng
    }

    public virtual void TakeDamage(int damage)
    {
        if (!IsAlive)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Heal(int amount)
    {
        if (!IsAlive)
        {
            return;
        }

        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    protected virtual void Die()
    {
        if (!IsAlive)
        {
            return;
        }

        IsAlive = false;

        OnEntityDied?.Invoke(this);

        Destroy(gameObject);
    }
}