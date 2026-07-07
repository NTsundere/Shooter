using _Project.Gameplay.Player.Input;
using _Project.Gameplay.Player.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Player.Runtime
{
    public sealed class PlayerRotation
    {
        private readonly PlayerView _view;
        private readonly IPlayerInput _input;
        private readonly float _sensitivity = 200f;
        private float _verticalRotation = 0f;

        public PlayerRotation(PlayerView view, IPlayerInput input)
        {
            _view = view;
            _input = input;
        }

        public void Tick(float deltaTime)
        {
            Vector2 look = _input.Look * _sensitivity * deltaTime;
            HandleHorizontalRotation(look.x);
            HandleVerticalRotation(look.y);
        }

        private void HandleHorizontalRotation(float horizontal)
        {
            _view.Transform.Rotate(Vector3.up, horizontal, Space.World);
        }

        private void HandleVerticalRotation(float vertical)
        {
            _verticalRotation -= vertical;
            _verticalRotation = Mathf.Clamp(_verticalRotation, -90f, 90f);
            _view.CameraTransform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
        }
    }
}