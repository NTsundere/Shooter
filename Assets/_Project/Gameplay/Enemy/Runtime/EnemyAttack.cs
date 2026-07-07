using _Project.Gameplay.Enemy.Presentation;
using _Project.Gameplay.Weapons.Runtime;
using UnityEngine;

namespace _Project.Gameplay.Enemy.Runtime
{
    public class EnemyAttack
    {
        private readonly Weapon _weapon;
        private readonly Transform _playerTransform;
        private readonly EnemyView _view;

        public EnemyAttack(EnemyView view, Weapon weapon, Transform playerTransform)
        {
            _view = view;
            _weapon = weapon;
            _playerTransform = playerTransform;
        }

        public void Tick()
        {
            _weapon.Tick();

            if (_playerTransform == null) return;

            TryFire();
            TryReload();
        }

        private void TryFire()
        {
            if (_weapon.CanFire)
            {
                Vector3 direction = (_playerTransform.position - _weapon.FirePoint.position).normalized;
                _weapon.Fire(direction, _weapon.FirePoint.position, _view.gameObject);
            }
        }

        private void TryReload()
        {
            if (!_weapon.IsReloading && _weapon.CurrentAmmo == 0)
            {
                Debug.Log("Enemy reloading");
                _weapon.StartReload();
            }
        }
    }
}