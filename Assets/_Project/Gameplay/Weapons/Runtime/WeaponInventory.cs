using System;
using System.Collections.Generic;
using _Project.Gameplay.Projectiles.Runtime;
using _Project.Gameplay.Weapons.Data;
using _Project.Gameplay.Weapons.Presentation;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace _Project.Gameplay.Weapons.Runtime
{
    public class WeaponInventory
    {
        private readonly DiContainer _container;
        private readonly Transform _weaponParent;
        private readonly IProjectileFactory _projectileFactory;

        private readonly List<WeaponEntry> _weapons = new List<WeaponEntry>();
        private int _currentIndex = -1;

        public event Action<Weapon> OnWeaponSwitched;
        
        public Weapon ActiveWeapon => (_currentIndex >= 0 && _currentIndex < _weapons.Count) 
            ? _weapons[_currentIndex].Logic 
            : null;
        
        public Transform ActiveFirePoint => (_currentIndex >= 0 && _currentIndex < _weapons.Count) 
            ? _weapons[_currentIndex].FirePoint 
            : null;

        private struct WeaponEntry
        {
            public Weapon Logic;
            public GameObject Visual;
            public Transform FirePoint;
        }

        public WeaponInventory(DiContainer container, Transform weaponParent, IProjectileFactory projectileFactory)
        {
            _container = container;
            _weaponParent = weaponParent;
            _projectileFactory = projectileFactory;
        }

        public void AddWeapon(WeaponData data)
        {
            GameObject visual = _container.InstantiatePrefab(data.weaponPrefab, _weaponParent);
            visual.SetActive(false);

            WeaponVisual visualComponent = visual.GetComponent<WeaponVisual>();
            if (visualComponent == null || visualComponent.FirePoint == null)
            {
                Debug.LogError($"WeaponVisual or FirePoint missing on {data.weaponName} prefab");
                Object.Destroy(visual);
                return;
            }

            Transform firePoint = visualComponent.FirePoint;

            var logic = new Weapon(data, _projectileFactory, firePoint, 1f);

            _weapons.Add(new WeaponEntry
            {
                Logic = logic,
                Visual = visual,
                FirePoint = firePoint
            });

            if (_weapons.Count == 1)
                SwitchTo(0);
        }

        public void SwitchTo(int index)
        {
            if (index < 0 || index >= _weapons.Count || index == _currentIndex) return;

            if (_currentIndex >= 0 && _currentIndex < _weapons.Count)
                _weapons[_currentIndex].Visual.SetActive(false);

            _currentIndex = index;
            _weapons[_currentIndex].Visual.SetActive(true);
            OnWeaponSwitched?.Invoke(ActiveWeapon);
        }

        public void Tick()
        {
            ActiveWeapon?.Tick();
        }
    }
}