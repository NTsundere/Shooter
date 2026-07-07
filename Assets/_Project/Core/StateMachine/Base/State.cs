using _Project.Core.StateMachine.Interfaces;

namespace _Project.Core.StateMachine.Base
{
    public abstract class State : IExitState
    {
        public virtual void Exit()
        {
        }
    }
}