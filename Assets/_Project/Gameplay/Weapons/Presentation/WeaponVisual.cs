using UnityEngine;

namespace _Project.Gameplay.Weapons.Presentation
{
    public class WeaponVisual : MonoBehaviour
    {
        [SerializeField] private Transform _firePoint;

        public Transform FirePoint => _firePoint;
    }
}