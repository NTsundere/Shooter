using System.Collections.Generic;
using _Project.Gameplay.Projectiles.Runtime;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Projectiles.Services
{
    public class ProjectileLifetimeService : IProjectileLifetimeService, ITickable
    {
        private readonly List<Projectile> _projectiles = new List<Projectile>();
        private readonly List<Projectile> _toRemove = new List<Projectile>();

        public void RegisterProjectile(Projectile projectile)
        {
            _projectiles.Add(projectile);
        }

        public void Tick()
        {
            _toRemove.Clear();
            foreach (var projectile in _projectiles)
            {
                projectile.Tick(Time.deltaTime);
                if (!projectile.IsAlive)
                {
                    _toRemove.Add(projectile);
                }
            }

            foreach (var projectile in _toRemove)
            {
                _projectiles.Remove(projectile);
            }
        }
    }
}