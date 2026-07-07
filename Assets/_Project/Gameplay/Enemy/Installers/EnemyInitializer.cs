using _Project.Gameplay.Combat;
using _Project.Gameplay.Enemy.Presentation;
using _Project.Gameplay.Enemy.Runtime;
using _Project.Gameplay.Enemy.Services;
using _Project.Gameplay.Player.Presentation;
using _Project.Gameplay.Projectiles.Runtime;
using _Project.Gameplay.Weapons.Data;
using _Project.Gameplay.Weapons.Runtime;
using UnityEngine;
using Zenject;

namespace _Project.Gameplay.Enemy.Installers
{
    public class EnemyInitializer : IInitializable
    {
        private readonly EnemyLifetimeService _enemyService;
        private readonly IProjectileFactory _projectileFactory;
        private readonly PlayerView _playerView;
        private readonly EnemyView[] _enemyViews;
        private readonly WeaponData[] _availableWeaponData;
        private readonly float _fireRateMultiplier;

        public EnemyInitializer(EnemyLifetimeService enemyService, IProjectileFactory projectileFactory, PlayerView playerView, 
            EnemyView[] enemyViews, WeaponData[] availableWeaponData, float fireRateMultiplier)
        {
            _enemyService = enemyService;
            _projectileFactory = projectileFactory;
            _playerView = playerView;
            _enemyViews = enemyViews;
            _availableWeaponData = availableWeaponData;
            _fireRateMultiplier = fireRateMultiplier;
        }

        public void Initialize()
        {
            foreach (var view in _enemyViews)
            {
                if (view == null) continue;
                CreateEnemy(view);
            }
        }

        private void CreateEnemy(EnemyView view)
        {
            WeaponData weaponData = _availableWeaponData[Random.Range(0, _availableWeaponData.Length)];

            GameObject weaponVisual = Object.Instantiate(weaponData.weaponPrefab, view.WeaponHolder);
            weaponVisual.transform.localPosition = Vector3.zero;
            weaponVisual.transform.localRotation = Quaternion.identity;

            Health health = new Health(100f);

            Weapon weapon = new Weapon(weaponData, _projectileFactory, view.FirePoint, _fireRateMultiplier);

            var logic = new EnemyBehaviour(view, health, weapon, _playerView.Transform);

            if (view.HealthBar != null)
                view.HealthBar.Initialize(health);

            view.SetLogic(logic);
            _enemyService.AddEnemy(logic);
        }
    }
}