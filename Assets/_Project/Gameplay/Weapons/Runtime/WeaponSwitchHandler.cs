using _Project.Gameplay.Player.Input;

namespace _Project.Gameplay.Weapons.Runtime
{
    public class WeaponSwitchHandler
    {
        private readonly IPlayerInput _input;
        private readonly WeaponInventory _inventory;

        public WeaponSwitchHandler(IPlayerInput input, WeaponInventory inventory)
        {
            _input = input;
            _inventory = inventory;
        }

        public void Tick()
        {
            if (_input.SwitchWeapon1) _inventory.SwitchTo(0);
            if (_input.SwitchWeapon2) _inventory.SwitchTo(1);
            if (_input.SwitchWeapon3) _inventory.SwitchTo(2);
            if (_input.SwitchWeapon4) _inventory.SwitchTo(3);
        }
    }
}