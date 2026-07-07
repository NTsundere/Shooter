using _Project.Gameplay.Weapons.Data;
using _Project.Gameplay.Weapons.Runtime;
using Zenject;

namespace _Project.Gameplay.Weapons.Installers
{
    public class WeaponInitializer : IInitializable
    {
        private readonly WeaponInventory _inventory;
        private readonly WeaponData[] _datas;

        public WeaponInitializer(WeaponInventory inventory, WeaponData[] datas)
        {
            _inventory = inventory;
            _datas = datas;
        }

        public void Initialize()
        {
            foreach (var data in _datas)
                _inventory.AddWeapon(data);
        }
    }
}