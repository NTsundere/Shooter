using System;
using _Project.Gameplay.Combat;
using _Project.Gameplay.Enemy.Presentation;
using _Project.Gameplay.Weapons.Runtime;
using UnityEngine;

namespace _Project.Gameplay.Enemy.Runtime
{
    public class EnemyBehaviour
    {
        private readonly Health _health;
        private readonly EnemyView _view;
        private readonly EnemyMovement _movement;
        private readonly EnemyRotation _rotation;
        private readonly EnemyAttack _attack;

        public event Action<EnemyBehaviour> OnDied;
        public bool IsDead => _health.IsDead;

        public EnemyBehaviour(EnemyView view, Health health, Weapon weapon, Transform playerTransform,
            float moveSpeed = 2f, float stoppingDistance = 1.5f, float radius = 5f)
        {
            _view = view;
            _health = health;

            _movement = new EnemyMovement(view, playerTransform, moveSpeed, stoppingDistance, radius);
            _rotation = new EnemyRotation(view, playerTransform);
            _attack = new EnemyAttack(view, weapon, playerTransform);
        }

        public void Tick()
        {
            if (IsDead)
            {
                OnDied?.Invoke(this);
                UnityEngine.Object.Destroy(_view.gameObject);
                return;
            }

            _movement.Tick();
            _rotation.Tick();
            _attack.Tick();
        }

        public void TakeDamage(float damage) => _health.TakeDamage(damage);
    }
}