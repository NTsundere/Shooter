using _Project.Gameplay.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.UI.Enemy
{
    public class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] private Slider _slider;

        private Health _health;
        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        public void Initialize(Health health)
        {
            _health = health;
            _health.OnHealthChanged += UpdateHealth;
            _health.OnDeath += OnDeath;
            UpdateHealth(_health.CurrentHealth);
            _slider.maxValue = 1f;
        }

        private void UpdateHealth(float currentHealth)
        {
            float normalized = currentHealth / _health.MaxHealth;
            _slider.value = normalized;
        }

        private void OnDeath()
        {
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_mainCamera != null)
                transform.LookAt(transform.position + _mainCamera.transform.forward);
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnHealthChanged -= UpdateHealth;
                _health.OnDeath -= OnDeath;
            }
        }
    }
}