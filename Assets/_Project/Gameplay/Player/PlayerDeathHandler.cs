using System;
using _Project.Core.Common;
using _Project.Core.StateMachine.Interfaces;
using _Project.Core.StateMachine.States;
using _Project.Gameplay.Combat;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Player
{
    public class PlayerDeathHandler : IDisposable, IInitializable
    {
        private readonly Health _playerHealth;
        private readonly IGameStateMachine _stateMachine;

        public PlayerDeathHandler(Health playerHealth, IGameStateMachine stateMachine)
        {
            _playerHealth = playerHealth;
            _stateMachine = stateMachine;
            _playerHealth.OnDeath += HandleDeath;
        }

        public void Initialize() { } 

        private void HandleDeath()
        {
            _stateMachine.Enter<LoadSceneState, string>(Scenes.Main);
        }

        public void Dispose() => _playerHealth.OnDeath -= HandleDeath;
    }
}