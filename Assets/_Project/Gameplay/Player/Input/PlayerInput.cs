using UnityEngine;

namespace _Project.Gameplay.Player.Input
{
    public class PlayerInput : IPlayerInput
    {
        public Vector2 Move =>
            new Vector2(
                UnityEngine.Input.GetAxisRaw("Horizontal"),
                UnityEngine.Input.GetAxisRaw("Vertical")).normalized;

        public Vector2 Look =>
            new Vector2(
                UnityEngine.Input.GetAxis("Mouse X"),
                UnityEngine.Input.GetAxis("Mouse Y"));
        
        public bool Jump => UnityEngine.Input.GetKeyDown(KeyCode.Space);
        public bool Fire => UnityEngine.Input.GetMouseButtonDown(0);
        public bool FireHold => UnityEngine.Input.GetMouseButton(0);
        public bool Reload => UnityEngine.Input.GetKeyDown(KeyCode.R);
        public bool SwitchWeapon1 => UnityEngine.Input.GetKeyDown(KeyCode.Alpha1);
        public bool SwitchWeapon2 => UnityEngine.Input.GetKeyDown(KeyCode.Alpha2);
        public bool SwitchWeapon3 => UnityEngine.Input.GetKeyDown(KeyCode.Alpha3);
        public bool SwitchWeapon4 => UnityEngine.Input.GetKeyDown(KeyCode.Alpha4);
    }
}