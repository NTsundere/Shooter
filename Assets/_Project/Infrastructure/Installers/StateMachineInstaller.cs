using _Project.Core.StateMachine.Runtime;
using _Project.Core.StateMachine.States;
using Zenject;

namespace _Project.Infrastructure.Installers
{
    public class StateMachineInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindStates();
            BindResolver();
            BindStateMachine();
        }

        private void BindStateMachine()
        {
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
        }

        private void BindResolver()
        {
            Container.BindInterfacesAndSelfTo<StateResolver>().AsSingle();
        }

        private void BindStates()
        {
            Container.BindInterfacesAndSelfTo<LoadSceneState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadDataState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadLevelState>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameCycleState>().AsSingle();
        }
    }
}