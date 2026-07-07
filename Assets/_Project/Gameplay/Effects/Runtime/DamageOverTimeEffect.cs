using _Project.Gameplay.Combat;

namespace _Project.Gameplay.Effects.Runtime
{
    public class DamageOverTimeEffect
    {
        private readonly IDamageable _target;
        private readonly float _damagePerSecond;
        private readonly float _duration;
        private float _elapsed;
        private float _nextTickTime;

        public bool IsFinished => _elapsed >= _duration;

        public DamageOverTimeEffect(IDamageable target, float damagePerSecond, float duration)
        {
            _target = target;
            _damagePerSecond = damagePerSecond;
            _duration = duration;
            _elapsed = 0f;
            _nextTickTime = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (IsFinished) return;

            _elapsed += deltaTime;
            _nextTickTime += deltaTime;

            if (_nextTickTime >= 1f)
            {
                _target.TakeDamage(_damagePerSecond);
                _nextTickTime -= 1f;
            }
        }
    }
}