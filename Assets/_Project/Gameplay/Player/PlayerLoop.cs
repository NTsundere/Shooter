using _Project.Gameplay.Player.Runtime;
using _Project.Gameplay.Weapons.Runtime;
using UnityEngine;

namespace _Project.Gameplay.Player
{
    public sealed class PlayerLoop
    {
        private readonly PlayerMovement _movement;
        private readonly PlayerRotation _rotation;
        private readonly WeaponInventory _inventory;
        private readonly WeaponFireHandler _fireHandler;
        private readonly WeaponSwitchHandler _weaponSwitchHandler;

        public PlayerLoop(PlayerMovement movement, PlayerRotation rotation, WeaponInventory inventory,
            WeaponFireHandler fireHandler, WeaponSwitchHandler weaponSwitchHandler)
        {
            _movement = movement;
            _rotation = rotation;
            _inventory = inventory;
            _fireHandler = fireHandler;
            _weaponSwitchHandler = weaponSwitchHandler;
        }

        public void Tick()
        {
            float deltaTime = Time.deltaTime;
            _movement.Tick(deltaTime);
            _rotation.Tick(deltaTime);

            _inventory.Tick();
            _weaponSwitchHandler.Tick();
            _fireHandler.Tick();
        }
    }
}