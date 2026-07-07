using _Project.Gameplay.Enemy.Presentation;
using _Project.Gameplay.Enemy.Services;
using _Project.Gameplay.Weapons.Data;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Enemy.Installers
{
    public class EnemyInstaller : MonoInstaller
    {
        [SerializeField] private EnemyView[] _enemyViews;
        [SerializeField] private WeaponData[] _availableWeaponData;
        [SerializeField] private float _fireRateMultiplier = 2f;

        public override void InstallBindings()
        {
            BindServices();
            BindEnemyInitializer();
        }

        private void BindServices()
        {
            Container.BindInterfacesAndSelfTo<EnemyLifetimeService>().AsSingle().NonLazy();
        }

        private void BindEnemyInitializer()
        {
            Container.Bind<IInitializable>()
                .To<EnemyInitializer>()
                .AsSingle()
                .WithArguments(_enemyViews, _availableWeaponData, _fireRateMultiplier);
        }
    }
}