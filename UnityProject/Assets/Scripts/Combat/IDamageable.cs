namespace SpaceShooter.Combat
{
    /// <summary>
    /// Interface for all objects that can take damage
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float damage);
        float CurrentHealth { get; }
        float MaxHealth { get; }
        bool IsAlive { get; }
    }
}

