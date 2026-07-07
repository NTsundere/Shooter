using System;

namespace _Project.Gameplay.Combat
{
    public class Health : IDamageable
    {
        private float _currentHealth;
        private readonly float _maxHealth;

        public event Action<float> OnHealthChanged;
        public event Action OnDeath;
        public event Action<float> OnDamageTaken;

        public bool IsDead => _currentHealth <= 0f;
        public float MaxHealth => _maxHealth;
        public float CurrentHealth => _currentHealth;

        public Health(float maxHealth)
        {
            _maxHealth = maxHealth;
            _currentHealth = maxHealth;
        }

        public void TakeDamage(float damage)
        {
            if (IsDead) return;

            _currentHealth -= damage;
            OnHealthChanged?.Invoke(_currentHealth);
            OnDamageTaken?.Invoke(damage);

            if (_currentHealth <= 0f)
            {
                _currentHealth = 0f;
                OnDeath?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead) return;
            _currentHealth = Math.Min(_currentHealth + amount, _maxHealth);
            OnHealthChanged?.Invoke(_currentHealth);
        }
    }
}