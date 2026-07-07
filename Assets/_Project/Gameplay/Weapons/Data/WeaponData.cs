using UnityEngine;

namespace _Project.Gameplay.Weapons.Data
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Game/WeaponData")]
    public class WeaponData : ScriptableObject
    {
        public string weaponName;
        public float damage;
        public float fireRate;
        public float range;
        public float spreadAngle;
        public float reloadTime;
        public int magazineSize;
        public bool isAutomatic;
        public int pelletCount = 1;
        
        public GameObject weaponPrefab;   
        public GameObject projectilePrefab;
        public float projectileSpeed;
        public float dotDamagePerSecond;  
        public float dotDuration;          
    }
}