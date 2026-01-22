using UnityEngine;
using System;

namespace HorrorGame.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;

        [Header("Sanity Settings")]
        [SerializeField] private float maxSanity = 100f;
        [SerializeField] private float currentSanity;
        [SerializeField] private float sanityDrainInDarkness = 5f;
        [SerializeField] private float sanityRecoveryInLight = 2f;

        [Header("Visual Effects")]
        [SerializeField] private float lowHealthThreshold = 30f;
        [SerializeField] private float lowSanityThreshold = 30f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public float HealthPercentage => currentHealth / maxHealth;

        public float MaxSanity => maxSanity;
        public float CurrentSanity => currentSanity;
        public float SanityPercentage => currentSanity / maxSanity;

        public bool IsLowHealth => currentHealth <= lowHealthThreshold;
        public bool IsLowSanity => currentSanity <= lowSanityThreshold;
        public bool IsDead => currentHealth <= 0;

        public event Action<float> OnHealthChanged;
        public event Action<float> OnSanityChanged;
        public event Action OnDeath;
        public event Action OnLowHealth;
        public event Action OnLowSanity;

        public static PlayerHealth Instance { get; private set; }

        private bool inLight = true;
        private FirstPersonController playerController;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            currentHealth = maxHealth;
            currentSanity = maxSanity;
            playerController = GetComponent<FirstPersonController>();
        }

        private void Update()
        {
            UpdateSanity();
            ApplyFearFromSanity();
        }

        private void UpdateSanity()
        {
            if (inLight)
            {
                currentSanity += sanityRecoveryInLight * Time.deltaTime;
            }
            else
            {
                currentSanity -= sanityDrainInDarkness * Time.deltaTime;
            }

            currentSanity = Mathf.Clamp(currentSanity, 0, maxSanity);
            OnSanityChanged?.Invoke(currentSanity);

            if (IsLowSanity)
            {
                OnLowSanity?.Invoke();
            }
        }

        private void ApplyFearFromSanity()
        {
            if (playerController != null)
            {
                float fearFromSanity = 1f - SanityPercentage;
                playerController.FearLevel = Mathf.Max(playerController.FearLevel, fearFromSanity * 0.5f);
            }
        }

        public void TakeDamage(float damage)
        {
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            OnHealthChanged?.Invoke(currentHealth);

            if (IsLowHealth && currentHealth > 0)
            {
                OnLowHealth?.Invoke();
            }

            if (IsDead)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            OnHealthChanged?.Invoke(currentHealth);
        }

        public void RestoreSanity(float amount)
        {
            currentSanity += amount;
            currentSanity = Mathf.Min(currentSanity, maxSanity);
            OnSanityChanged?.Invoke(currentSanity);
        }

        public void DrainSanity(float amount)
        {
            currentSanity -= amount;
            currentSanity = Mathf.Max(0, currentSanity);
            OnSanityChanged?.Invoke(currentSanity);

            if (IsLowSanity)
            {
                OnLowSanity?.Invoke();
            }
        }

        public void SetInLight(bool isInLight)
        {
            inLight = isInLight;
        }

        private void Die()
        {
            OnDeath?.Invoke();

            if (playerController != null)
            {
                playerController.Freeze();
            }

            // Trigger game over through GameManager
            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.GameOver();
            }
        }
    }
}
