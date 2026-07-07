namespace _Project.Core.StateMachine.Interfaces
{
    public interface IGameStateMachine
    {
        void Enter<TState>()
            where TState : class, IEnterState;

        void Enter<TState, TPayload>(TPayload payload)
            where TState : class, IPayloadState<TPayload>;
    }
}