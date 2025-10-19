using UnityEngine;
using System;

namespace SpaceShooter.Player
{
    /// <summary>
    /// Manages player health, shields, and damage handling
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        
        [Header("Shield Settings")]
        [SerializeField] private float maxShield = 50f;
        [SerializeField] private float currentShield;
        [SerializeField] private float shieldRegenRate = 5f;
        [SerializeField] private float shieldRegenDelay = 3f;
        
        [Header("Invulnerability")]
        [SerializeField] private float invulnerabilityDuration = 2f;
        [SerializeField] private float flickerInterval = 0.1f;
        
        [Header("Visual Effects")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private GameObject damageEffect;
        [SerializeField] private SpriteRenderer shipRenderer;
        
        [Header("Audio")]
        [SerializeField] private AudioClip damageSound;
        [SerializeField] private AudioClip shieldHitSound;
        [SerializeField] private AudioClip explosionSound;
        
        private float _lastDamageTime;
        private bool _isInvulnerable;
        private AudioSource _audioSource;
        
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public float CurrentShield => currentShield;
        public float MaxShield => maxShield;
        public bool IsAlive => currentHealth > 0;
        
        public event Action<float, float> OnHealthChanged;
        public event Action<float, float> OnShieldChanged;
        public event Action OnPlayerDeath;

        private void Awake()
        {
            currentHealth = maxHealth;
            currentShield = maxShield;
            _audioSource = GetComponent<AudioSource>();
            
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            if (shipRenderer == null)
            {
                shipRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void Update()
        {
            RegenerateShield();
        }

        public void TakeDamage(float damage)
        {
            if (_isInvulnerable || !IsAlive) return;
            
            _lastDamageTime = Time.time;
            
            // Shield absorbs damage first
            if (currentShield > 0)
            {
                float shieldDamage = Mathf.Min(damage, currentShield);
                currentShield -= shieldDamage;
                damage -= shieldDamage;
                
                OnShieldChanged?.Invoke(currentShield, maxShield);
                PlaySound(shieldHitSound);
                
                if (damage <= 0)
                {
                    ShowDamageEffect();
                    return;
                }
            }
            
            // Apply remaining damage to health
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            PlaySound(damageSound);
            ShowDamageEffect();
            
            if (currentHealth <= 0)
            {
                Die();
            }
            else
            {
                StartCoroutine(ActivateInvulnerability());
            }
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void RestoreShield(float amount)
        {
            currentShield = Mathf.Min(currentShield + amount, maxShield);
            OnShieldChanged?.Invoke(currentShield, maxShield);
        }

        public void UpgradeMaxHealth(float amount)
        {
            maxHealth += amount;
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void UpgradeMaxShield(float amount)
        {
            maxShield += amount;
            currentShield = Mathf.Min(currentShield + amount, maxShield);
            OnShieldChanged?.Invoke(currentShield, maxShield);
        }

        private void RegenerateShield()
        {
            if (currentShield < maxShield && Time.time - _lastDamageTime > shieldRegenDelay)
            {
                currentShield += shieldRegenRate * Time.deltaTime;
                currentShield = Mathf.Min(currentShield, maxShield);
                OnShieldChanged?.Invoke(currentShield, maxShield);
            }
        }

        private void Die()
        {
            PlaySound(explosionSound);
            
            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            
            OnPlayerDeath?.Invoke();
            
            // Disable player controls and visuals
            gameObject.SetActive(false);
        }

        private void ShowDamageEffect()
        {
            if (damageEffect != null)
            {
                GameObject effect = Instantiate(damageEffect, transform.position, Quaternion.identity);
                Destroy(effect, 1f);
            }
        }

        private System.Collections.IEnumerator ActivateInvulnerability()
        {
            _isInvulnerable = true;
            float endTime = Time.time + invulnerabilityDuration;
            
            while (Time.time < endTime)
            {
                if (shipRenderer != null)
                {
                    shipRenderer.enabled = !shipRenderer.enabled;
                }
                yield return new WaitForSeconds(flickerInterval);
            }
            
            if (shipRenderer != null)
            {
                shipRenderer.enabled = true;
            }
            
            _isInvulnerable = false;
        }

        private void PlaySound(AudioClip clip)
        {
            if (_audioSource != null && clip != null)
            {
                _audioSource.PlayOneShot(clip);
            }
        }
    }
}

