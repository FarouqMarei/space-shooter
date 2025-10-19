using UnityEngine;

namespace SpaceShooter.Environment
{
    /// <summary>
    /// Asteroid obstacle that can be destroyed
    /// </summary>
    public class Asteroid : MonoBehaviour, Combat.IDamageable
    {
        [Header("Asteroid Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private int scoreValue = 50;
        
        [Header("Physics")]
        [SerializeField] private float minRotationSpeed = -20f;
        [SerializeField] private float maxRotationSpeed = 20f;
        [SerializeField] private float minDriftSpeed = 0.5f;
        [SerializeField] private float maxDriftSpeed = 2f;
        
        [Header("Fragments")]
        [SerializeField] private GameObject[] fragmentPrefabs;
        [SerializeField] private int minFragments = 2;
        [SerializeField] private int maxFragments = 4;
        
        [Header("Effects")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private GameObject damageEffect;
        
        private Rigidbody2D _rb;
        
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsAlive => currentHealth > 0;

        private void Awake()
        {
            currentHealth = maxHealth;
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            InitializePhysics();
        }

        private void InitializePhysics()
        {
            if (_rb != null)
            {
                // Random rotation
                _rb.angularVelocity = Random.Range(minRotationSpeed, maxRotationSpeed);
                
                // Random drift
                Vector2 driftDirection = Random.insideUnitCircle.normalized;
                float driftSpeed = Random.Range(minDriftSpeed, maxDriftSpeed);
                _rb.velocity = driftDirection * driftSpeed;
            }
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            ShowDamageEffect();
            
            if (currentHealth <= 0)
            {
                Destroy();
            }
        }

        private void Destroy()
        {
            // Spawn explosion
            if (explosionEffect != null)
            {
                GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
                UnityEngine.Object.Destroy(explosion, 2f);
            }
            
            // Spawn fragments
            SpawnFragments();
            
            // Award score
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
            }
            
            UnityEngine.Object.Destroy(gameObject);
        }

        private void SpawnFragments()
        {
            if (fragmentPrefabs.Length == 0) return;
            
            int fragmentCount = Random.Range(minFragments, maxFragments + 1);
            
            for (int i = 0; i < fragmentCount; i++)
            {
                GameObject fragmentPrefab = fragmentPrefabs[Random.Range(0, fragmentPrefabs.Length)];
                GameObject fragment = Instantiate(fragmentPrefab, transform.position, Random.rotation);
                
                // Apply explosive force
                Rigidbody2D fragmentRb = fragment.GetComponent<Rigidbody2D>();
                if (fragmentRb != null)
                {
                    Vector2 explosionDirection = Random.insideUnitCircle.normalized;
                    fragmentRb.AddForce(explosionDirection * Random.Range(2f, 5f), ForceMode2D.Impulse);
                    fragmentRb.angularVelocity = Random.Range(-180f, 180f);
                }
                
                // Make fragments smaller and weaker
                fragment.transform.localScale = transform.localScale * 0.5f;
                
                var asteroidComponent = fragment.GetComponent<Asteroid>();
                if (asteroidComponent != null)
                {
                    asteroidComponent.SetHealth(maxHealth * 0.3f);
                }
                
                // Destroy fragments after some time
                UnityEngine.Object.Destroy(fragment, Random.Range(10f, 20f));
            }
        }

        private void ShowDamageEffect()
        {
            if (damageEffect != null)
            {
                GameObject effect = Instantiate(damageEffect, transform.position, Quaternion.identity);
                UnityEngine.Object.Destroy(effect, 0.5f);
            }
        }

        public void SetHealth(float health)
        {
            maxHealth = health;
            currentHealth = health;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Damage player on collision
            if (collision.gameObject.CompareTag("Player"))
            {
                var playerHealth = collision.gameObject.GetComponent<Player.PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(20f);
                }
            }
        }
    }
}

