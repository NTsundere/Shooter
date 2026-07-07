using _Project.Gameplay.Effects.Services;
using _Project.Gameplay.Projectiles.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Projectiles.Runtime
{
    public class ProjectileFactory : IProjectileFactory
    {
        private readonly IProjectileLifetimeService _projectileService;
        private readonly EffectService _effectService;

        public ProjectileFactory(IProjectileLifetimeService projectileService, EffectService effectService)
        {
            _projectileService = projectileService;
            _effectService = effectService;
        }

        public void CreateProjectile(GameObject prefab, Vector3 position, Vector3 direction,
            float speed, float damage, float lifetime, GameObject owner,
            float dotDamage = 0f, float dotDuration = 0f)
        {
            GameObject instance = Object.Instantiate(prefab, position, Quaternion.LookRotation(direction));
            ProjectileView view = instance.GetComponent<ProjectileView>();
            if (view != null)
            {
                view.Initialize(damage, owner);
                var projectile = new Projectile(view, direction, speed, damage, lifetime, owner,
                    _effectService, dotDamage, dotDuration);
                _projectileService.RegisterProjectile(projectile);
            }
        }
    }
}