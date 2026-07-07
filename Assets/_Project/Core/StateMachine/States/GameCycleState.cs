using _Project.Core.StateMachine.Base;
using _Project.Core.StateMachine.Interfaces;
using _Project.Gameplay.Enemy.Services;
using _Project.Gameplay.Player;

namespace _Project.Core.StateMachine.States
{
    public sealed class GameCycleState : State, IEnterState, ITickState
    {
        private readonly PlayerLoop _playerLoop;
        private readonly EnemyLifetimeService _enemyLifetimeService;

        public GameCycleState(PlayerLoop playerLoop,EnemyLifetimeService enemyLifetimeService)
        {
            _playerLoop = playerLoop;
            _enemyLifetimeService = enemyLifetimeService;
        }

        public void Enter()
        {   
        }

        public override void Exit()
        {
        }

        public void Tick()
        {
            _playerLoop.Tick();
            _enemyLifetimeService.Tick();
        }
    }
}