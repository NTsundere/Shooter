using System;
using _Project.Gameplay.Weapons.Data;

namespace _Project.Gameplay.Weapons.Runtime
{
    public class WeaponAmmo
    {
        private readonly WeaponData _data;
        private int _currentAmmo;
        private bool _isReloading;
        private float _reloadTimer;

        public event Action<int> OnAmmoChanged;
        public event Action OnReloadStarted;
        public event Action OnReloadFinished;

        public int MaxAmmo => _data.magazineSize;
        public int CurrentAmmo => _currentAmmo;
        public bool IsReloading => _isReloading;
        public bool CanFire => !_isReloading && _currentAmmo > 0;

        public WeaponAmmo(WeaponData data)
        {
            _data = data;
            _currentAmmo = data.magazineSize;
            OnAmmoChanged?.Invoke(_currentAmmo);
        }

        public void Tick()
        {
            if (_isReloading)
            {
                _reloadTimer -= UnityEngine.Time.deltaTime;
                if (_reloadTimer <= 0f)
                {
                    CompleteReload();
                }
            }
        }

        public void ConsumeAmmo()
        {
            if (_currentAmmo > 0)
            {
                _currentAmmo--;
                OnAmmoChanged?.Invoke(_currentAmmo);
                if (_currentAmmo == 0) StartReload();
            }
        }

        public void StartReload()
        {
            if (_isReloading || _currentAmmo == _data.magazineSize) return;
            _isReloading = true;
            _reloadTimer = _data.reloadTime;
            OnReloadStarted?.Invoke();
        }

        public void ReloadImmediate()
        {
            if (_isReloading)
                CompleteReload();
        }

        private void CompleteReload()
        {
            _isReloading = false;
            _currentAmmo = _data.magazineSize;
            OnReloadFinished?.Invoke();
            OnAmmoChanged?.Invoke(_currentAmmo);
        }
    }
}