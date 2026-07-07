using _Project.Gameplay.Player.Input;
using _Project.Gameplay.Player.Presentation;
using UnityEngine;

namespace _Project.Gameplay.Weapons.Runtime
{
    public class WeaponFireHandler
    {
        private readonly IPlayerInput _input;
        private readonly WeaponInventory _inventory;
        private readonly PlayerView _playerView;

        public WeaponFireHandler(IPlayerInput input, WeaponInventory inventory, PlayerView playerView)
        {
            _input = input;
            _inventory = inventory;
            _playerView = playerView;
        }

        public void Tick()
        {
            var weapon = _inventory.ActiveWeapon;
            if (weapon == null) return;

            ProcessFireInput(weapon);
            ProcessReloadInput(weapon);
        }

        private void ProcessFireInput(Weapon weapon)
        {
            bool shouldFire = weapon.IsAutomatic ? _input.FireHold : _input.Fire;
            if (!shouldFire) return;

            if (weapon.CanFire)
            {
                var firePoint = _inventory.ActiveFirePoint;
                if (firePoint == null) return;

                Vector3 direction = Camera.main.transform.forward;
                Vector3 origin = firePoint.position;
                weapon.Fire(direction, origin, _playerView.gameObject);
            }
            else if (!weapon.IsReloading && weapon.CurrentAmmo == 0)
            {
                weapon.StartReload();
            }
        }

        private void ProcessReloadInput(Weapon weapon)
        {
            if (_input.Reload)
                weapon.StartReload();
        }
    }
}