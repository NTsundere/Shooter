using _Project.Gameplay.Combat;
using _Project.Gameplay.Weapons.Runtime;
using Zenject;

namespace _Project.UI.Player
{
    public class UIInitializer : IInitializable
    {
        private readonly PlayerHealthUI _healthUI;
        private readonly PlayerAmmoUI _ammoUI;
        private readonly Health _health;
        private readonly WeaponInventory _inventory;

        public UIInitializer(PlayerHealthUI healthUI, PlayerAmmoUI ammoUI, Health health, WeaponInventory inventory)
        {
            _healthUI = healthUI;
            _ammoUI = ammoUI;
            _health = health;
            _inventory = inventory;
        }

        public void Initialize()
        {
            _healthUI.Initialize(_health);
            _ammoUI.Initialize(_inventory);
        }
    }
}