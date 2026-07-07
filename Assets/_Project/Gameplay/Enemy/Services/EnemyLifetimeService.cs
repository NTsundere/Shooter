using System.Collections.Generic;
using _Project.Gameplay.Enemy.Runtime;

namespace _Project.Gameplay.Enemy.Services
{
    public class EnemyLifetimeService
    {
        private readonly List<EnemyBehaviour> _enemies = new List<EnemyBehaviour>();

        public void AddEnemy(EnemyBehaviour enemy)
        {
            _enemies.Add(enemy);
            enemy.OnDied += RemoveEnemy;
        }

        private void RemoveEnemy(EnemyBehaviour enemy)
        {
            enemy.OnDied -= RemoveEnemy;
            _enemies.Remove(enemy);
        }

        public void Tick()
        {
            foreach (var enemy in _enemies.ToArray())
            {
                enemy.Tick();
            }
        }
    }
}