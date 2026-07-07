using _Project.Gameplay.Combat;
using _Project.Gameplay.Effects.Services;
using _Project.Gameplay.Player.Input;
using _Project.Gameplay.Player.Presentation;
using _Project.Gameplay.Player.Runtime;
using _Project.Gameplay.Projectiles.Runtime;
using _Project.Gameplay.Projectiles.Services;
using _Project.Gameplay.Weapons.Data;
using _Project.Gameplay.Weapons.Installers;
using _Project.Gameplay.Weapons.Runtime;
using _Project.UI.Player;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Player.Installers
{
    public sealed class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private PlayerView _playerView;
        [SerializeField] private Transform _weaponParent;
        [SerializeField] private WeaponData[] _weaponDatas;
        [SerializeField] private PlayerHealthUI _playerHealthUI;
        [SerializeField] private PlayerAmmoUI _playerAmmoUI;

        public override void InstallBindings()
        {
            BindPlayer();
            BindInput();
            BindWeapons();
            BindProjectiles();
            BindEffects();
            BindUI();
            BindDeathHandler();
            BindLoop();
        }

        private void BindPlayer()
        {
            Container.Bind<PlayerView>().FromInstance(_playerView).AsSingle();
            Container.Bind<PlayerMovement>().AsSingle();
            Container.Bind<PlayerRotation>().AsSingle();

            Health health = new Health(100f);
            Container.Bind<Health>().FromInstance(health).AsSingle();
            _playerView.SetHealth(health);
        }

        private void BindInput()
        {
            Container.Bind<IPlayerInput>().To<PlayerInput>().AsSingle();
        }

        private void BindWeapons()
        {
            Container.Bind<Transform>().WithId("WeaponParent").FromInstance(_weaponParent).AsSingle();
            Container.Bind<WeaponInventory>().AsSingle().WithArguments(_weaponParent);
            Container.Bind<WeaponFireHandler>().AsSingle();
            Container.Bind<WeaponSwitchHandler>().AsSingle();

            Container.Bind<IInitializable>()
                .To<WeaponInitializer>()
                .AsSingle()
                .WithArguments(_weaponDatas);
        }

        private void BindProjectiles()
        {
            Container.BindInterfacesAndSelfTo<ProjectileLifetimeService>().AsSingle();
            Container.Bind<IProjectileFactory>().To<ProjectileFactory>().AsSingle();
        }

        private void BindEffects()
        {
            Container.BindInterfacesAndSelfTo<EffectService>().AsSingle().NonLazy();
        }

        private void BindUI()
        {
            Container.BindInterfacesAndSelfTo<UIInitializer>()
                .AsSingle()
                .WithArguments(_playerHealthUI, _playerAmmoUI)
                .NonLazy(); 
        }

        private void BindDeathHandler()
        {
            Container.BindInterfacesAndSelfTo<PlayerDeathHandler>().AsSingle().NonLazy();
        }

        private void BindLoop()
        {
            Container.Bind<PlayerLoop>().AsSingle();
        }
    }
}