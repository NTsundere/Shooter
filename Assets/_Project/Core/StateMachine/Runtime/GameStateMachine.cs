using _Project.Core.StateMachine.Interfaces;
using Zenject;

namespace _Project.Core.StateMachine.Runtime
{
    public class GameStateMachine : IGameStateMachine, ITickable, IFixedTickable, ILateTickable
    {
        private readonly IStateResolver _resolver;

        private IState _currentState;

        public GameStateMachine(IStateResolver resolver)
        {
            _resolver = resolver;
        }

        public void Tick()
        {
            (_currentState as ITickState)?.Tick();
        }

        public void FixedTick()
        {
            (_currentState as IFixedTickState)?.FixedTick();
        }

        public void LateTick()
        {
            (_currentState as ILateTickState)?.LateTick();
        }

        public void Enter<TState>()
            where TState : class, IEnterState
        {
            ChangeState<TState>().Enter();
        }

        public void Enter<TState, TPayload>(TPayload payload)
            where TState : class, IPayloadState<TPayload>
        {
            ChangeState<TState>().Enter(payload);
        }

        private TState ChangeState<TState>()
            where TState : class, IState
        {
            (_currentState as IExitState)?.Exit();

            var state = _resolver.Resolve<TState>();

            _currentState = state;

            return state;
        }
    }
}