using _Project.Core.StateMachine.Interfaces;
using UnityEngine;

namespace _Project.Core.StateMachine.States
{
    internal class LoadDataState : IEnterState
    {
        private readonly IGameStateMachine _gameStateMachine;

        public LoadDataState(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }
        
        public void Enter()
        {
            Debug.Log("[Вход] Загрузка данных....");
            _gameStateMachine.Enter<LoadLevelState>();
        }

        public void Exit()
        {
            Debug.Log("[Выход] Загрузка данных....");
        }
    }
}