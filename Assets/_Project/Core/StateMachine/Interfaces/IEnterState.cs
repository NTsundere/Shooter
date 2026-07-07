namespace _Project.Core.StateMachine.Interfaces
{
    public interface IEnterState : IExitState
    {
        void Enter();
    }
    
    public interface IEnterState<in TPayload> : IExitState
    {
        void Enter(TPayload payload);
    }
}