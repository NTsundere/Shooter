using _Project.Gameplay.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.UI.Player
{
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField] private Slider _slider;
        [SerializeField] private Image _fillImage; 

        private Health _health;

        public void Initialize(Health health)
        {
            _health = health;
            _health.OnHealthChanged += UpdateHealth;
            UpdateHealth(_health.CurrentHealth);
            _slider.maxValue = 1f;
        }

        private void UpdateHealth(float currentHealth)
        {
            float normalized = currentHealth / _health.MaxHealth;
            _slider.value = normalized;
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnHealthChanged -= UpdateHealth;
        }
    }
}