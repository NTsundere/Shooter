using _Project.Gameplay.Combat;
using _Project.Gameplay.Effects.Runtime;
using _Project.Gameplay.Effects.Services;
using _Project.Gameplay.Projectiles.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Projectiles.Runtime
{
    public class Projectile
    {
        private readonly ProjectileView _view;
        private readonly Vector3 _direction;
        private readonly float _speed;
        private readonly float _damage;
        private readonly GameObject _owner;
        private readonly EffectService _effectService;
        private readonly float _dotDamage;
        private readonly float _dotDuration;
        private float _remainingLifetime;

        public Projectile(ProjectileView view, Vector3 direction, float speed, float damage, float lifetime,
                          GameObject owner, EffectService effectService, float dotDamage = 0f, float dotDuration = 0f)
        {
            _view = view;
            _direction = direction.normalized;
            _speed = speed;
            _damage = damage;
            _owner = owner;
            _effectService = effectService;
            _dotDamage = dotDamage;
            _dotDuration = dotDuration;
            _remainingLifetime = lifetime;
        }

        public bool IsAlive => _remainingLifetime > 0f && _view != null && _view.gameObject != null;

        public void Tick(float deltaTime)
        {
            if (!IsAlive) return;

            _remainingLifetime -= deltaTime;
            TryMove(deltaTime);
            CheckLifetime();
        }

        private void TryMove(float deltaTime)
        {
            Vector3 movement = _direction * _speed * deltaTime;
            float stepLength = movement.magnitude;

            if (stepLength > 0.001f)
            {
                if (CheckHit(stepLength))
                    return;
            }

            _view.transform.position += movement;
        }

        private bool CheckHit(float stepLength)
        {
            RaycastHit hit;
            if (Physics.Raycast(_view.transform.position, _direction, out hit, stepLength))
            {
                if (hit.collider.gameObject != _owner && hit.collider.GetComponent<ProjectileView>() == null)
                {
                    IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        damageable.TakeDamage(_damage);

                        if (_dotDamage > 0 && _dotDuration > 0)
                        {
                            var effect = new DamageOverTimeEffect(damageable, _dotDamage, _dotDuration);
                            _effectService.AddEffect(effect);
                        }
                    }
                    _view.DestroyProjectile();
                    return true;
                }
            }
            return false;
        }

        private void CheckLifetime()
        {
            if (_remainingLifetime <= 0f)
                _view.DestroyProjectile();
        }
    }
}