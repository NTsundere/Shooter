namespace _Project.Gameplay.Projectiles.Runtime
{
    public interface IProjectileLifetimeService
    {
        void RegisterProjectile(Projectile projectile);
        void Tick();
    }
}