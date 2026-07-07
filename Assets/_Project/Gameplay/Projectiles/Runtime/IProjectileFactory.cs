using UnityEngine;

namespace _Project.Gameplay.Projectiles.Runtime
{
    public interface IProjectileFactory
    {
        void CreateProjectile(GameObject prefab, Vector3 position, Vector3 direction,
            float speed, float damage, float lifetime, GameObject owner,
            float dotDamage = 0f, float dotDuration = 0f);
    }
}