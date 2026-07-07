using _Project.Gameplay.Weapons.Data;
using UnityEngine;
using System;
using _Project.Gameplay.Projectiles.Runtime;
using Random = UnityEngine.Random;

namespace _Project.Gameplay.Weapons.Runtime
{
    public class Weapon
    {
        private readonly WeaponData _data;
        private readonly IProjectileFactory _projectileFactory;
        private readonly Transform _firePoint;
        private readonly float _fireRateMultiplier;
        private readonly WeaponAmmo _ammo;

        private float _nextFireTime;

        public Transform FirePoint => _firePoint;
        public bool IsAutomatic => _data.isAutomatic;
        public int MaxAmmo => _ammo.MaxAmmo;
        public int CurrentAmmo => _ammo.CurrentAmmo;
        public bool IsReloading => _ammo.IsReloading;
        public bool CanFire => !_ammo.IsReloading && _ammo.CurrentAmmo > 0 && Time.time >= _nextFireTime;

        public event Action<int> OnAmmoChanged
        {
            add => _ammo.OnAmmoChanged += value;
            remove => _ammo.OnAmmoChanged -= value;
        }
        public event Action OnReloadStarted
        {
            add => _ammo.OnReloadStarted += value;
            remove => _ammo.OnReloadStarted -= value;
        }
        public event Action OnReloadFinished
        {
            add => _ammo.OnReloadFinished += value;
            remove => _ammo.OnReloadFinished -= value;
        }

        public Weapon(WeaponData data, IProjectileFactory projectileFactory, Transform firePoint, float fireRateMultiplier = 1f)
        {
            _data = data;
            _projectileFactory = projectileFactory;
            _firePoint = firePoint;
            _fireRateMultiplier = fireRateMultiplier;
            _ammo = new WeaponAmmo(data);
            _nextFireTime = 0f;
        }

        public void Tick()
        {
            _ammo.Tick();
        }

        public void Fire(Vector3 direction, Vector3 origin, GameObject owner)
        {
            if (!CanFire) return;

            float spreadRad = _data.spreadAngle * Mathf.Deg2Rad;
            for (int i = 0; i < _data.pelletCount; i++)
            {
                Vector3 spreadDirection = direction + Random.insideUnitSphere * spreadRad;
                spreadDirection.Normalize();
                
                _projectileFactory.CreateProjectile(
                    _data.projectilePrefab,
                    origin,
                    spreadDirection,
                    _data.projectileSpeed,
                    _data.damage,
                    _data.range / _data.projectileSpeed,
                    owner,
                    _data.dotDamagePerSecond,
                    _data.dotDuration
                );
            }

            _ammo.ConsumeAmmo();
            _nextFireTime = Time.time + (1f / (_data.fireRate * _fireRateMultiplier));
        }

        public void StartReload() => _ammo.StartReload();
        public void ReloadImmediate() => _ammo.ReloadImmediate();
    }
}