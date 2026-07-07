using UnityEngine;

namespace _Project.Gameplay.Player.Input
{
    public interface IPlayerInput
    {
        Vector2 Move { get; }
        Vector2 Look { get; }
        bool Jump { get; }
        bool Fire { get; }
        bool FireHold { get; }
        bool Reload { get; }
        bool SwitchWeapon1 { get; }
        bool SwitchWeapon2 { get; }
        bool SwitchWeapon3 { get; }
        bool SwitchWeapon4 { get; }
    }
}