using UnityEngine;
using System;

namespace SpaceShooter.Enemy
{
    /// <summary>
    /// Base enemy ship with health, damage handling, and rewards
    /// </summary>
    public class EnemyShip : MonoBehaviour, Combat.IDamageable
    {
        [Header("Enemy Stats")]
        [SerializeField] private EnemyType enemyType;
        [SerializeField] private float maxHealth = 50f;
        [SerializeField] private float currentHealth;
        [SerializeField] private int scoreValue = 100;
        [SerializeField] private int experienceValue = 10;
        
        [Header("Loot")]
        [SerializeField] private GameObject[] powerUpPrefabs;
        [SerializeField] private float powerUpDropChance = 0.3f;
        
        [Header("Visual Effects")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private GameObject damageEffect;
        [SerializeField] private SpriteRenderer shipRenderer;
        
        [Header("Audio")]
        [SerializeField] private AudioClip damageSound;
        [SerializeField] private AudioClip explosionSound;
        
        private EnemyAI _enemyAI;
        private AudioSource _audioSource;
        
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsAlive => currentHealth > 0;
        public EnemyType Type => enemyType;
        
        public event Action<EnemyShip> OnEnemyDestroyed;

        private void Awake()
        {
            currentHealth = maxHealth;
            _enemyAI = GetComponent<EnemyAI>();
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

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            PlaySound(damageSound);
            ShowDamageEffect();
            
            // Flash red when damaged
            if (shipRenderer != null)
            {
                StartCoroutine(FlashDamage());
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            PlaySound(explosionSound);
            
            // Spawn explosion effect
            if (explosionEffect != null)
            {
                GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
                Destroy(explosion, 2f);
            }
            
            // Drop power-up randomly
            if (powerUpPrefabs.Length > 0 && UnityEngine.Random.value < powerUpDropChance)
            {
                int randomIndex = UnityEngine.Random.Range(0, powerUpPrefabs.Length);
                Instantiate(powerUpPrefabs[randomIndex], transform.position, Quaternion.identity);
            }
            
            // Notify game manager for score and experience
            OnEnemyDestroyed?.Invoke(this);
            GameManager.Instance?.AddScore(scoreValue);
            GameManager.Instance?.AddExperience(experienceValue);
            
            Destroy(gameObject);
        }

        private void ShowDamageEffect()
        {
            if (damageEffect != null)
            {
                GameObject effect = Instantiate(damageEffect, transform.position, Quaternion.identity);
                Destroy(effect, 0.5f);
            }
        }

        private System.Collections.IEnumerator FlashDamage()
        {
            Color originalColor = shipRenderer.color;
            shipRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            shipRenderer.color = originalColor;
        }

        private void PlaySound(AudioClip clip)
        {
            if (_audioSource != null && clip != null)
            {
                _audioSource.PlayOneShot(clip);
            }
        }

        public void Initialize(EnemyType type, float health, int score, int experience)
        {
            enemyType = type;
            maxHealth = health;
            currentHealth = health;
            scoreValue = score;
            experienceValue = experience;
        }
    }

    public enum EnemyType
    {
        Scout,      // Fast, weak, basic attacks
        Fighter,    // Balanced stats
        Heavy,      // Slow, strong, high health
        Bomber,     // Launches missiles
        Elite       // Boss-type enemy
    }
}

