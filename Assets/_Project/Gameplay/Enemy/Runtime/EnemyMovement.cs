using _Project.Gameplay.Enemy.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Enemy.Runtime
{
    public class EnemyMovement
    {
        private readonly EnemyView _view;
        private readonly Transform _playerTransform;
        private readonly float _moveSpeed;
        private readonly float _stoppingDistance;
        private readonly float _radius;
        private readonly Vector3 _startPosition;

        private float _sideDirection = 1f;
        private float _directionChangeTimer = 0f;
        private readonly float _directionChangeInterval = 2f;

        private bool _isStopped;
        private float _stopTimer;
        private readonly float _stopDuration = 3f;
        private readonly float _stopChance = 0.33f;

        public EnemyMovement(EnemyView view, Transform playerTransform, float moveSpeed, float stoppingDistance, float radius)
        {
            _view = view;
            _playerTransform = playerTransform;
            _moveSpeed = moveSpeed;
            _stoppingDistance = stoppingDistance;
            _radius = radius;
            _startPosition = view.Transform.position;
            _sideDirection = Random.Range(0, 2) == 0 ? 1f : -1f;
        }

        public void Tick()
        {
            if (_playerTransform == null) return;

            if (_isStopped)
            {
                _stopTimer -= Time.deltaTime;
                if (_stopTimer <= 0f)
                {
                    _isStopped = false;
                    _directionChangeTimer = _directionChangeInterval * 0.5f;
                }
                return; 
            }

            UpdateSideDirection();
            Vector3 moveDirection = CalculateMoveDirection();
            ApplyMovement(moveDirection);
        }

        private void UpdateSideDirection()
        {
            _directionChangeTimer -= Time.deltaTime;
            if (_directionChangeTimer <= 0f)
            {
                _sideDirection = Random.Range(0, 2) == 0 ? 1f : -1f;
                _directionChangeTimer = _directionChangeInterval;

                if (Random.value < _stopChance)
                {
                    _isStopped = true;
                    _stopTimer = _stopDuration;
                }
            }
        }

        private Vector3 CalculateMoveDirection()
        {
            Vector3 directionToPlayer = (_playerTransform.position - _view.Transform.position).normalized;
            float distance = Vector3.Distance(_view.Transform.position, _playerTransform.position);

            Vector3 moveDirection = directionToPlayer;
            Vector3 side = Vector3.Cross(Vector3.up, directionToPlayer).normalized;
            moveDirection += side * _sideDirection * 0.5f;

            if (distance < _stoppingDistance)
                moveDirection = -directionToPlayer;

            moveDirection.Normalize();

            Vector3 newPos = _view.Transform.position + moveDirection * _moveSpeed * Time.deltaTime;
            if (Vector3.Distance(_startPosition, newPos) > _radius)
            {
                Vector3 toCenter = (_startPosition - _view.Transform.position).normalized;
                moveDirection = toCenter;
                moveDirection.Normalize();
            }

            return moveDirection;
        }

        private void ApplyMovement(Vector3 direction)
        {
            Vector3 movement = direction * _moveSpeed * Time.deltaTime;
            _view.CharacterController.Move(movement);
        }
    }
}