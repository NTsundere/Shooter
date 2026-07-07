using _Project.Gameplay.Combat;
using _Project.Gameplay.Enemy.Runtime;
using _Project.UI.Enemy;
using UnityEngine;

namespace _Project.Gameplay.Enemy.Presentation
{
    public class EnemyView : MonoBehaviour, IDamageable
    {
        [SerializeField] private Transform _firePoint;
        [SerializeField] private Transform _weaponHolder;
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private EnemyHealthBar _healthBar;

        private EnemyBehaviour _behaviour;

        public Transform FirePoint => _firePoint;
        public Transform Transform => transform;
        public Transform WeaponHolder => _weaponHolder;
        public CharacterController CharacterController => _characterController;
        public EnemyHealthBar  HealthBar => _healthBar;

        public void SetLogic(EnemyBehaviour behaviour) => _behaviour = behaviour;

        public void TakeDamage(float damage) => _behaviour?.TakeDamage(damage);

        public bool IsDead => _behaviour == null || _behaviour.IsDead;
    }
}