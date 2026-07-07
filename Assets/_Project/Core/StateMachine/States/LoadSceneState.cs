using _Project.Core.Infrastructure.SceneManagement;
using _Project.Core.StateMachine.Interfaces;

namespace _Project.Core.StateMachine.States
{
    public class LoadSceneState : IEnterState<string>, IPayloadState<string>
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;

        public LoadSceneState(IGameStateMachine gameStateMachine, ISceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }
        
        public void Enter(string sceneName)
        {
            _sceneLoader.LoadScene(sceneName, ChangeState);
        }

        private void ChangeState()
        {
            _gameStateMachine.Enter<LoadDataState>();
        }

        public void Exit()
        {
            
        }
    }
}