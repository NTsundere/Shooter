using _Project.Gameplay.Combat;
using UnityEngine;

namespace _Project.Gameplay.Projectiles.Presentation
{
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public class ProjectileView : MonoBehaviour
    {
        private float _damage;
        private GameObject _owner;

        public void Initialize(float damage, GameObject owner)
        {
            _damage = damage;
            _owner = owner;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _owner) return;
            if (other.GetComponent<ProjectileView>() != null) return;
            if (other.CompareTag("Location"))
            {
                DestroyProjectile();
                return;
            }

            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(_damage);
            }

            DestroyProjectile();
        }

        public void DestroyProjectile()
        {
            Destroy(gameObject);
        }
    }
}