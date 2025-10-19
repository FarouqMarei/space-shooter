using UnityEngine;

namespace SpaceShooter.Effects
{
    /// <summary>
    /// Explosion visual effect with particles and animation
    /// </summary>
    public class ExplosionEffect : MonoBehaviour
    {
        [Header("Effect Settings")]
        [SerializeField] private float lifetime = 2f;
        [SerializeField] private float explosionForce = 10f;
        [SerializeField] private float explosionRadius = 5f;
        
        [Header("Visuals")]
        [SerializeField] private ParticleSystem particles;
        [SerializeField] private Light explosionLight;
        [SerializeField] private AnimationCurve lightIntensityCurve;
        [SerializeField] private float maxLightIntensity = 3f;
        
        [Header("Audio")]
        [SerializeField] private AudioClip explosionSound;
        
        private float _timeAlive;

        private void Start()
        {
            // Play particle system
            if (particles != null)
            {
                particles.Play();
            }
            
            // Play sound
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }
            
            // Apply physics force to nearby objects
            ApplyExplosionForce();
            
            // Auto-destroy
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            _timeAlive += Time.deltaTime;
            
            // Animate light intensity
            if (explosionLight != null && lightIntensityCurve != null)
            {
                float t = _timeAlive / lifetime;
                explosionLight.intensity = lightIntensityCurve.Evaluate(t) * maxLightIntensity;
            }
        }

        private void ApplyExplosionForce()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
            
            foreach (Collider2D col in colliders)
            {
                Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 direction = (rb.position - (Vector2)transform.position).normalized;
                    float distance = Vector2.Distance(transform.position, rb.position);
                    float force = explosionForce * (1f - distance / explosionRadius);
                    
                    rb.AddForce(direction * force, ForceMode2D.Impulse);
                }
            }
        }
    }
}

