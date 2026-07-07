using _Project.Core.StateMachine.Interfaces;
using UnityEngine;

namespace _Project.Core.StateMachine.States
{
    internal class LoadLevelState : IEnterState
    {
        private readonly IGameStateMachine _gameStateMachine;

        public LoadLevelState(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public void Enter()
        {
            Debug.Log("[Вход] Загрузка уровня....");
            _gameStateMachine.Enter<GameCycleState>();
        }

        public void Exit()
        {
            Debug.Log("[Выход] Загрузка уровня....");
        }
    }
}