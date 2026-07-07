using _Project.Gameplay.Combat;
using UnityEngine;

namespace _Project.Gameplay.Player.Presentation
{
    public class PlayerView : MonoBehaviour, IDamageable
    {
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Transform _cameraTransform;
        private Health _health;

        public void SetHealth(Health health) => _health = health;

        public void TakeDamage(float damage)
        {
            _health?.TakeDamage(damage);
        }

        public bool IsDead => _health?.IsDead ?? true;

        public CharacterController CharacterController => _characterController;
        public Transform Transform => transform;
        public Transform CameraTransform => _cameraTransform;
    }
}