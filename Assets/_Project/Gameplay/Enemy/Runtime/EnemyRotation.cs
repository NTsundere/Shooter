using _Project.Gameplay.Enemy.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Enemy.Runtime
{
    public class EnemyRotation
    {
        private readonly EnemyView _view;
        private readonly Transform _playerTransform;
        private readonly float _rotationSpeed;

        public EnemyRotation(EnemyView view, Transform playerTransform, float rotationSpeed = 5f)
        {
            _view = view;
            _playerTransform = playerTransform;
            _rotationSpeed = rotationSpeed;
        }

        public void Tick()
        {
            if (_playerTransform == null) return;
            RotateTowardsPlayer();
        }

        private void RotateTowardsPlayer()
        {
            Vector3 direction = (_playerTransform.position - _view.Transform.position).normalized;
            direction.y = 0f;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                _view.Transform.rotation = Quaternion.Slerp(_view.Transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }
        }
    }
}