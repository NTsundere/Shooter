using _Project.Gameplay.Weapons.Runtime;
using UnityEngine;
using TMPro;

namespace _Project.UI.Player
{
    public class PlayerAmmoUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _ammoText;
        [SerializeField] private GameObject _reloadIndicator; 

        private WeaponInventory _inventory;
        private Weapon _currentWeapon;

        public void Initialize(WeaponInventory inventory)
        {
            _inventory = inventory;
            _inventory.OnWeaponSwitched += OnWeaponSwitched;

            OnWeaponSwitched(_inventory.ActiveWeapon);
        }

        private void OnWeaponSwitched(Weapon weapon)
        {
            if (_currentWeapon != null)
            {
                _currentWeapon.OnAmmoChanged -= UpdateAmmo;
                _currentWeapon.OnReloadStarted -= OnReloadStarted;
                _currentWeapon.OnReloadFinished -= OnReloadFinished;
            }

            _currentWeapon = weapon;

            if (_currentWeapon != null)
            {
                _currentWeapon.OnAmmoChanged += UpdateAmmo;
                _currentWeapon.OnReloadStarted += OnReloadStarted;
                _currentWeapon.OnReloadFinished += OnReloadFinished;
                UpdateAmmo(_currentWeapon.CurrentAmmo);
                _reloadIndicator.SetActive(false);
            }
            else
            {
                _ammoText.text = "0/0";
                _reloadIndicator.SetActive(false);
            }
        }

        private void UpdateAmmo(int ammo)
        {
            if (_currentWeapon != null)
                _ammoText.text = $"{ammo}/{_currentWeapon.MaxAmmo}";
        }

        private void OnReloadStarted()
        {
            _reloadIndicator.SetActive(true);
        }

        private void OnReloadFinished()
        {
            _reloadIndicator.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_inventory != null)
                _inventory.OnWeaponSwitched -= OnWeaponSwitched;
            if (_currentWeapon != null)
            {
                _currentWeapon.OnAmmoChanged -= UpdateAmmo;
                _currentWeapon.OnReloadStarted -= OnReloadStarted;
                _currentWeapon.OnReloadFinished -= OnReloadFinished;
            }
        }
    }
}