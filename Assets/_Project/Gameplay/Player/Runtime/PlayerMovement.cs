using _Project.Gameplay.Player.Input;
using _Project.Gameplay.Player.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Player.Runtime
{
    public sealed class PlayerMovement
    {
        private readonly PlayerView _view;
        private readonly IPlayerInput _input;
        private float _verticalVelocity;

        private const float Speed = 7f;
        private const float Gravity = -9.81f;
        private const float JumpHeight = 2f;

        public PlayerMovement(PlayerView view, IPlayerInput input)
        {
            _view = view;
            _input = input;
        }

        public void Tick(float deltaTime)
        {
            Vector3 moveDirection = GetHorizontalMovement();
            HandleVerticalMovement(deltaTime);
            ApplyJump();
            ApplyGravity(deltaTime);

            Vector3 movement = moveDirection * Speed * deltaTime;
            movement.y = _verticalVelocity * deltaTime;
            _view.CharacterController.Move(movement);
        }

        private Vector3 GetHorizontalMovement()
        {
            Vector2 moveInput = _input.Move;
            if (moveInput.sqrMagnitude <= 0.01f)
                return Vector3.zero;

            Vector3 forward = _view.Transform.forward;
            Vector3 right = _view.Transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            return (forward * moveInput.y + right * moveInput.x).normalized;
        }

        private void HandleVerticalMovement(float deltaTime)
        {
            if (_view.CharacterController.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = 0f;
        }

        private void ApplyJump()
        {
            if (_input.Jump && _view.CharacterController.isGrounded)
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }

        private void ApplyGravity(float deltaTime)
        {
            _verticalVelocity += Gravity * deltaTime;
        }
    }
}