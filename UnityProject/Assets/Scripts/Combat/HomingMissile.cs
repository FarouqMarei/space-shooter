using UnityEngine;

namespace SpaceShooter.Combat
{
    /// <summary>
    /// Missile that homes in on a target
    /// </summary>
    public class HomingMissile : MonoBehaviour
    {
        [Header("Missile Settings")]
        [SerializeField] private float speed = 15f;
        [SerializeField] private float rotationSpeed = 200f;
        [SerializeField] private float damage = 30f;
        [SerializeField] private float lifetime = 5f;
        [SerializeField] private float explosionRadius = 2f;
        
        [Header("Homing Settings")]
        [SerializeField] private float homingStrength = 5f;
        [SerializeField] private float maxHomingDistance = 20f;
        
        [Header("Effects")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private TrailRenderer trail;
        [SerializeField] private ParticleSystem thrusterEffect;
        
        private Transform _target;
        private Rigidbody2D _rb;
        private bool _hasExploded;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            Destroy(gameObject, lifetime);
        }

        private void Start()
        {
            // Initial forward movement
            _rb.velocity = transform.up * speed;
        }

        private void FixedUpdate()
        {
            if (_hasExploded) return;
            
            if (_target != null && Vector2.Distance(transform.position, _target.position) <= maxHomingDistance)
            {
                // Calculate direction to target
                Vector2 direction = (_target.position - transform.position).normalized;
                
                // Rotate towards target
                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
                float newAngle = Mathf.MoveTowardsAngle(_rb.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);
                _rb.MoveRotation(newAngle);
                
                // Apply homing force
                Vector2 homingForce = direction * homingStrength;
                _rb.AddForce(homingForce);
                
                // Clamp velocity to max speed
                if (_rb.velocity.magnitude > speed)
                {
                    _rb.velocity = _rb.velocity.normalized * speed;
                }
            }
            else
            {
                // No target or out of range, just move forward
                _rb.velocity = transform.up * speed;
            }
        }

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_hasExploded) return;
            
            // Don't hit the player who fired it
            if (collision.CompareTag("Player")) return;
            
            // Explode on contact with anything else
            if (collision.CompareTag("Enemy") || collision.CompareTag("Obstacle"))
            {
                Explode();
            }
        }

        private void Explode()
        {
            _hasExploded = true;
            
            // Apply damage to all enemies in radius
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            
            foreach (Collider2D hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Enemy"))
                {
                    var damageable = hitCollider.GetComponent<IDamageable>();
                    if (damageable != null)
                    {
                        // Calculate damage falloff based on distance
                        float distance = Vector2.Distance(transform.position, hitCollider.transform.position);
                        float damageMultiplier = 1f - (distance / explosionRadius);
                        float finalDamage = damage * damageMultiplier;
                        
                        damageable.TakeDamage(finalDamage);
                    }
                }
            }
            
            // Spawn explosion effect
            if (explosionEffect != null)
            {
                GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
                Destroy(explosion, 2f);
            }
            
            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            // Draw explosion radius
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
            
            // Draw homing range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, maxHomingDistance);
        }
    }
}

