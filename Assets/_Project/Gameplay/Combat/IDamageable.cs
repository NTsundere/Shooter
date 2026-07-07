namespace _Project.Gameplay.Combat
{
    public interface IDamageable
    {
        void TakeDamage(float damage);
        bool IsDead { get; }
    }
}