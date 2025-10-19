using UnityEngine;

namespace SpaceShooter.Combat
{
    /// <summary>
    /// Base class for all projectiles (lasers, bullets, etc.)
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Header("Projectile Settings")]
        [SerializeField] private float speed = 20f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private bool isPlayerProjectile = true;
        
        [Header("Visual Effects")]
        [SerializeField] private GameObject hitEffect;
        [SerializeField] private TrailRenderer trail;
        
        private Rigidbody2D _rb;
        private bool _hasHit;

        public float Damage => damage;
        public bool IsPlayerProjectile => isPlayerProjectile;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            Destroy(gameObject, lifetime);
        }

        private void Start()
        {
            // Set initial velocity
            if (_rb != null)
            {
                _rb.velocity = transform.up * speed;
            }
        }

        public void SetDamage(float newDamage)
        {
            damage = newDamage;
        }

        public void SetSpeed(float newSpeed)
        {
            speed = newSpeed;
            if (_rb != null)
            {
                _rb.velocity = transform.up * speed;
            }
        }

        public void SetIsPlayerProjectile(bool isPlayer)
        {
            isPlayerProjectile = isPlayer;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_hasHit) return;
            
            // Don't hit the shooter
            if (isPlayerProjectile && collision.CompareTag("Player")) return;
            if (!isPlayerProjectile && collision.CompareTag("Enemy")) return;
            
            // Check for valid targets
            bool shouldDestroy = false;
            
            if (isPlayerProjectile)
            {
                // Player projectile hits enemies and obstacles
                if (collision.CompareTag("Enemy") || collision.CompareTag("Obstacle"))
                {
                    var healthComponent = collision.GetComponent<IDamageable>();
                    if (healthComponent != null)
                    {
                        healthComponent.TakeDamage(damage);
                    }
                    shouldDestroy = true;
                }
            }
            else
            {
                // Enemy projectile hits player
                if (collision.CompareTag("Player"))
                {
                    var playerHealth = collision.GetComponent<Player.PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.TakeDamage(damage);
                    }
                    shouldDestroy = true;
                }
            }
            
            if (shouldDestroy)
            {
                _hasHit = true;
                ShowHitEffect();
                Destroy(gameObject);
            }
        }

        private void ShowHitEffect()
        {
            if (hitEffect != null)
            {
                GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
                Destroy(effect, 1f);
            }
        }
    }
}

