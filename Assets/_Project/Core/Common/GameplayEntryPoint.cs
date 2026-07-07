using _Project.Core.StateMachine.Interfaces;
using _Project.Core.StateMachine.States;
using UnityEngine;
using Zenject;

namespace _Project.Core.Common
{
    public class GameplayEntryPoint : IInitializable
    {
        private readonly IGameStateMachine _stateMachine;

        public GameplayEntryPoint(IGameStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _stateMachine.Enter<LoadDataState>();
        }
    }
}