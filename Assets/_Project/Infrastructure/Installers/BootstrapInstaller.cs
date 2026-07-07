using _Project.Core.Common;
using _Project.Core.Infrastructure.SceneManagement;
using Zenject;

namespace _Project.Infrastructure.Installers
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ISceneLoader>().To<SceneLoader>().AsSingle();
        }

        public override void Start()
        {
            Container.Resolve<ISceneLoader>().LoadScene(Scenes.Main);
        }
    }
}