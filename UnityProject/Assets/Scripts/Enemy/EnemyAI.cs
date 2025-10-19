using UnityEngine;

namespace SpaceShooter.Enemy
{
    /// <summary>
    /// AI controller for enemy ships with multiple behavior patterns
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        [Header("AI Behavior")]
        [SerializeField] private AIBehavior behavior = AIBehavior.Patrol;
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private float attackRange = 5f;
        
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 100f;
        
        [Header("Patrol Settings")]
        [SerializeField] private float patrolRadius = 5f;
        [SerializeField] private float waypointReachedDistance = 0.5f;
        
        [Header("Combat")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 1f;
        [SerializeField] private float projectileSpeed = 10f;
        
        private Transform _player;
        private Rigidbody2D _rb;
        private Vector2 _patrolTarget;
        private Vector2 _initialPosition;
        private float _nextFireTime;
        private AIState _currentState;

        private enum AIState
        {
            Idle,
            Patrol,
            Chase,
            Attack,
            Retreat
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _initialPosition = transform.position;
            _patrolTarget = GetRandomPatrolPoint();
        }

        private void Start()
        {
            // Find player
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _player = playerObject.transform;
            }
            
            SetInitialState();
        }

        private void Update()
        {
            if (_player == null) return;
            
            UpdateAIState();
            ExecuteCurrentState();
        }

        private void SetInitialState()
        {
            switch (behavior)
            {
                case AIBehavior.Patrol:
                    _currentState = AIState.Patrol;
                    break;
                case AIBehavior.Guard:
                    _currentState = AIState.Idle;
                    break;
                case AIBehavior.Aggressive:
                    _currentState = AIState.Chase;
                    break;
            }
        }

        private void UpdateAIState()
        {
            float distanceToPlayer = Vector2.Distance(transform.position, _player.position);
            
            switch (_currentState)
            {
                case AIState.Idle:
                case AIState.Patrol:
                    if (distanceToPlayer <= detectionRange)
                    {
                        _currentState = AIState.Chase;
                    }
                    break;
                    
                case AIState.Chase:
                    if (distanceToPlayer <= attackRange)
                    {
                        _currentState = AIState.Attack;
                    }
                    else if (distanceToPlayer > detectionRange * 1.5f)
                    {
                        if (behavior == AIBehavior.Patrol)
                        {
                            _currentState = AIState.Patrol;
                            _patrolTarget = GetRandomPatrolPoint();
                        }
                        else
                        {
                            _currentState = AIState.Idle;
                        }
                    }
                    break;
                    
                case AIState.Attack:
                    if (distanceToPlayer > attackRange)
                    {
                        _currentState = AIState.Chase;
                    }
                    break;
            }
        }

        private void ExecuteCurrentState()
        {
            switch (_currentState)
            {
                case AIState.Idle:
                    HandleIdle();
                    break;
                case AIState.Patrol:
                    HandlePatrol();
                    break;
                case AIState.Chase:
                    HandleChase();
                    break;
                case AIState.Attack:
                    HandleAttack();
                    break;
            }
        }

        private void HandleIdle()
        {
            // Stop movement
            _rb.velocity = Vector2.Lerp(_rb.velocity, Vector2.zero, Time.deltaTime * 2f);
            
            // Face player if in detection range
            if (_player != null)
            {
                FaceTarget(_player.position);
            }
        }

        private void HandlePatrol()
        {
            // Move to patrol target
            Vector2 direction = (_patrolTarget - (Vector2)transform.position).normalized;
            _rb.velocity = direction * moveSpeed;
            
            FaceTarget(_patrolTarget);
            
            // Check if reached waypoint
            if (Vector2.Distance(transform.position, _patrolTarget) < waypointReachedDistance)
            {
                _patrolTarget = GetRandomPatrolPoint();
            }
        }

        private void HandleChase()
        {
            if (_player == null) return;
            
            // Move towards player
            Vector2 direction = (_player.position - transform.position).normalized;
            _rb.velocity = direction * moveSpeed;
            
            FaceTarget(_player.position);
        }

        private void HandleAttack()
        {
            if (_player == null) return;
            
            // Strafe around player
            Vector2 directionToPlayer = (_player.position - transform.position).normalized;
            Vector2 strafeDirection = new Vector2(-directionToPlayer.y, directionToPlayer.x);
            
            // Combine forward and strafe movement
            Vector2 movement = (directionToPlayer * 0.3f + strafeDirection * 0.7f) * moveSpeed;
            _rb.velocity = movement;
            
            FaceTarget(_player.position);
            
            // Fire at player
            TryFire();
        }

        private void FaceTarget(Vector2 target)
        {
            Vector2 direction = target - (Vector2)transform.position;
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            float newAngle = Mathf.MoveTowardsAngle(_rb.rotation, targetAngle, rotationSpeed * Time.deltaTime);
            _rb.MoveRotation(newAngle);
        }

        private void TryFire()
        {
            if (Time.time < _nextFireTime) return;
            if (projectilePrefab == null || firePoint == null) return;
            
            _nextFireTime = Time.time + fireRate;
            
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            
            // Configure projectile as enemy projectile
            var projectileComponent = projectile.GetComponent<Combat.Projectile>();
            if (projectileComponent != null)
            {
                projectileComponent.SetIsPlayerProjectile(false);
                projectileComponent.SetSpeed(projectileSpeed);
            }
        }

        private Vector2 GetRandomPatrolPoint()
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * patrolRadius;
            return _initialPosition + randomOffset;
        }

        private void OnDrawGizmosSelected()
        {
            // Draw detection range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            
            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            // Draw patrol radius
            Gizmos.color = Color.blue;
            Vector3 patrolCenter = Application.isPlaying ? (Vector3)_initialPosition : transform.position;
            Gizmos.DrawWireSphere(patrolCenter, patrolRadius);
        }
    }

    public enum AIBehavior
    {
        Patrol,      // Patrols area, chases when player detected
        Guard,       // Stays in place, attacks when player in range
        Aggressive   // Always chases player
    }
}

