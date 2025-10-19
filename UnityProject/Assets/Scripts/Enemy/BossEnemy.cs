using UnityEngine;
using System.Collections;

namespace SpaceShooter.Enemy
{
    /// <summary>
    /// Boss enemy with multiple phases and special attacks
    /// </summary>
    public class BossEnemy : MonoBehaviour, Combat.IDamageable
    {
        [Header("Boss Stats")]
        [SerializeField] private string bossName = "Sector Boss";
        [SerializeField] private float maxHealth = 1000f;
        [SerializeField] private float currentHealth;
        [SerializeField] private int scoreValue = 5000;
        [SerializeField] private int experienceValue = 500;
        
        [Header("Boss Phases")]
        [SerializeField] private float phase2HealthThreshold = 0.66f;
        [SerializeField] private float phase3HealthThreshold = 0.33f;
        private int _currentPhase = 1;
        
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float rotationSpeed = 50f;
        
        [Header("Weapons")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private GameObject missilePrefab;
        [SerializeField] private Transform[] firePoints;
        [SerializeField] private float normalFireRate = 0.5f;
        [SerializeField] private float burstFireRate = 0.1f;
        [SerializeField] private int burstCount = 5;
        
        [Header("Special Attacks")]
        [SerializeField] private GameObject laserBeamPrefab;
        [SerializeField] private GameObject homingMissileWavePrefab;
        [SerializeField] private float specialAttackCooldown = 10f;
        
        [Header("Effects")]
        [SerializeField] private GameObject explosionEffect;
        [SerializeField] private GameObject phaseTransitionEffect;
        [SerializeField] private SpriteRenderer shipRenderer;
        
        private Transform _player;
        private Rigidbody2D _rb;
        private float _nextFireTime;
        private float _nextSpecialAttackTime;
        private bool _isInSpecialAttack;
        private Vector2 _movementTarget;
        
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsAlive => currentHealth > 0;
        public int CurrentPhase => _currentPhase;

        private void Awake()
        {
            currentHealth = maxHealth;
            _rb = GetComponent<Rigidbody2D>();
            
            if (shipRenderer == null)
            {
                shipRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void Start()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _player = playerObject.transform;
            }
            
            _movementTarget = transform.position;
            
            // Show boss health bar
            UIManager.Instance?.ShowBossHealthBar(bossName, currentHealth, maxHealth);
        }

        private void Update()
        {
            if (_player == null || !IsAlive) return;
            
            HandleMovement();
            HandleCombat();
            UpdateHealthBar();
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            
            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);
            
            StartCoroutine(FlashDamage());
            
            // Check for phase transitions
            float healthPercent = currentHealth / maxHealth;
            
            if (_currentPhase == 1 && healthPercent <= phase2HealthThreshold)
            {
                TransitionToPhase(2);
            }
            else if (_currentPhase == 2 && healthPercent <= phase3HealthThreshold)
            {
                TransitionToPhase(3);
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void HandleMovement()
        {
            // Move in a pattern based on phase
            switch (_currentPhase)
            {
                case 1:
                    // Slow circular movement
                    float circleRadius = 5f;
                    float circleSpeed = 0.5f;
                    float angle = Time.time * circleSpeed;
                    _movementTarget = _player.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * circleRadius;
                    break;
                    
                case 2:
                    // More aggressive movement
                    if (Vector2.Distance(transform.position, _movementTarget) < 1f)
                    {
                        _movementTarget = _player.position + (Vector3)UnityEngine.Random.insideUnitCircle * 7f;
                    }
                    break;
                    
                case 3:
                    // Erratic movement
                    if (Vector2.Distance(transform.position, _movementTarget) < 0.5f || UnityEngine.Random.value < 0.02f)
                    {
                        _movementTarget = _player.position + (Vector3)UnityEngine.Random.insideUnitCircle * 5f;
                    }
                    break;
            }
            
            // Move towards target
            Vector2 direction = (_movementTarget - (Vector2)transform.position).normalized;
            _rb.velocity = direction * moveSpeed;
            
            // Face player
            Vector2 directionToPlayer = (_player.position - transform.position).normalized;
            float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg - 90f;
            float newAngle = Mathf.MoveTowardsAngle(_rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);
            _rb.MoveRotation(newAngle);
        }

        private void HandleCombat()
        {
            if (_isInSpecialAttack) return;
            
            // Normal firing
            if (Time.time >= _nextFireTime)
            {
                switch (_currentPhase)
                {
                    case 1:
                        FireNormal();
                        _nextFireTime = Time.time + normalFireRate;
                        break;
                        
                    case 2:
                        StartCoroutine(FireBurst());
                        _nextFireTime = Time.time + normalFireRate * 2f;
                        break;
                        
                    case 3:
                        StartCoroutine(FireSpread());
                        _nextFireTime = Time.time + normalFireRate * 1.5f;
                        break;
                }
            }
            
            // Special attacks
            if (Time.time >= _nextSpecialAttackTime)
            {
                StartCoroutine(ExecuteSpecialAttack());
                _nextSpecialAttackTime = Time.time + specialAttackCooldown;
            }
        }

        private void FireNormal()
        {
            foreach (Transform firePoint in firePoints)
            {
                if (firePoint != null)
                {
                    GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
                    var proj = projectile.GetComponent<Combat.Projectile>();
                    if (proj != null)
                    {
                        proj.SetIsPlayerProjectile(false);
                        proj.SetDamage(15f);
                    }
                }
            }
        }

        private IEnumerator FireBurst()
        {
            for (int i = 0; i < burstCount; i++)
            {
                FireNormal();
                yield return new WaitForSeconds(burstFireRate);
            }
        }

        private IEnumerator FireSpread()
        {
            int spreadCount = 8;
            float angleStep = 360f / spreadCount;
            
            for (int i = 0; i < spreadCount; i++)
            {
                float angle = i * angleStep;
                Quaternion rotation = Quaternion.Euler(0, 0, angle);
                
                GameObject projectile = Instantiate(projectilePrefab, transform.position, rotation);
                var proj = projectile.GetComponent<Combat.Projectile>();
                if (proj != null)
                {
                    proj.SetIsPlayerProjectile(false);
                    proj.SetDamage(10f);
                }
            }
            
            yield return null;
        }

        private IEnumerator ExecuteSpecialAttack()
        {
            _isInSpecialAttack = true;
            
            switch (_currentPhase)
            {
                case 1:
                    // Launch homing missiles
                    for (int i = 0; i < 3; i++)
                    {
                        if (missilePrefab != null)
                        {
                            GameObject missile = Instantiate(missilePrefab, transform.position, Quaternion.identity);
                            var homingMissile = missile.GetComponent<Combat.HomingMissile>();
                            if (homingMissile != null && _player != null)
                            {
                                homingMissile.SetTarget(_player);
                            }
                        }
                        yield return new WaitForSeconds(0.3f);
                    }
                    break;
                    
                case 2:
                    // Laser beam attack
                    if (laserBeamPrefab != null)
                    {
                        GameObject laser = Instantiate(laserBeamPrefab, transform.position, transform.rotation);
                        Destroy(laser, 2f);
                    }
                    yield return new WaitForSeconds(2f);
                    break;
                    
                case 3:
                    // Massive missile wave
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = i * 45f;
                        Quaternion rotation = Quaternion.Euler(0, 0, angle);
                        
                        if (missilePrefab != null)
                        {
                            GameObject missile = Instantiate(missilePrefab, transform.position, rotation);
                        }
                        yield return new WaitForSeconds(0.1f);
                    }
                    break;
            }
            
            _isInSpecialAttack = false;
        }

        private void TransitionToPhase(int newPhase)
        {
            _currentPhase = newPhase;
            
            // Show phase transition effect
            if (phaseTransitionEffect != null)
            {
                GameObject effect = Instantiate(phaseTransitionEffect, transform.position, Quaternion.identity);
                effect.transform.SetParent(transform);
                Destroy(effect, 2f);
            }
            
            // Increase boss stats
            moveSpeed *= 1.2f;
            
            UIManager.Instance?.ShowMessage($"{bossName} - Phase {_currentPhase}!");
        }

        private void Die()
        {
            // Hide boss health bar
            UIManager.Instance?.HideBossHealthBar();
            
            // Spawn massive explosion
            if (explosionEffect != null)
            {
                GameObject explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
                Destroy(explosion, 3f);
            }
            
            // Award score and experience
            GameManager.Instance?.AddScore(scoreValue);
            GameManager.Instance?.AddExperience(experienceValue);
            GameManager.Instance?.OnBossDefeated();
            
            Destroy(gameObject);
        }

        private void UpdateHealthBar()
        {
            UIManager.Instance?.UpdateBossHealthBar(currentHealth, maxHealth);
        }

        private IEnumerator FlashDamage()
        {
            if (shipRenderer != null)
            {
                Color originalColor = shipRenderer.color;
                shipRenderer.color = Color.red;
                yield return new WaitForSeconds(0.1f);
                shipRenderer.color = originalColor;
            }
        }
    }
}

