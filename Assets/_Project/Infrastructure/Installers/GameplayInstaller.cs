using _Project.Core.Common;
using Zenject;

namespace _Project.Infrastructure.Installers
{
    public class GameplayInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<GameplayEntryPoint>()
                .AsSingle();
        }
    }
}