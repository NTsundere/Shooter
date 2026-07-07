using Zenject;

namespace _Project.Core.StateMachine.Runtime
{
    public interface IStateResolver
    {
        T Resolve<T>();
    }

    public class StateResolver : IStateResolver
    {
        private readonly DiContainer _container;

        public StateResolver(DiContainer container)
        {
            _container = container;
        }

        public T Resolve<T>()
        {
            return _container.Resolve<T>();
        }
    }
}