using UnityEngine;

namespace SpaceShooter.PowerUps
{
    /// <summary>
    /// Base power-up that can be collected by the player
    /// </summary>
    public class PowerUp : MonoBehaviour
    {
        [Header("Power-Up Settings")]
        [SerializeField] private PowerUpType powerUpType;
        [SerializeField] private float floatSpeed = 1f;
        [SerializeField] private float floatAmplitude = 0.5f;
        [SerializeField] private float rotationSpeed = 50f;
        [SerializeField] private float lifetime = 10f;
        
        [Header("Effects")]
        [SerializeField] private GameObject collectEffect;
        [SerializeField] private AudioClip collectSound;
        
        private Vector3 _startPosition;
        private float _timeAlive;
        private bool _isCollected;

        private void Start()
        {
            _startPosition = transform.position;
        }

        private void Update()
        {
            if (_isCollected) return;
            
            _timeAlive += Time.deltaTime;
            
            // Floating animation
            float newY = _startPosition.y + Mathf.Sin(_timeAlive * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            
            // Rotation
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
            
            // Destroy after lifetime
            if (_timeAlive >= lifetime)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_isCollected) return;
            
            if (collision.CompareTag("Player"))
            {
                ApplyPowerUp(collision.gameObject);
                _isCollected = true;
                
                ShowCollectEffect();
                PlayCollectSound();
                
                Destroy(gameObject);
            }
        }

        private void ApplyPowerUp(GameObject player)
        {
            switch (powerUpType)
            {
                case PowerUpType.Health:
                    var playerHealth = player.GetComponent<Player.PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.Heal(25f);
                        UIManager.Instance?.ShowMessage("Health Restored!");
                    }
                    break;
                    
                case PowerUpType.Shield:
                    playerHealth = player.GetComponent<Player.PlayerHealth>();
                    if (playerHealth != null)
                    {
                        playerHealth.RestoreShield(50f);
                        UIManager.Instance?.ShowMessage("Shield Restored!");
                    }
                    break;
                    
                case PowerUpType.WeaponUpgrade:
                    var weaponSystem = player.GetComponent<Player.PlayerWeaponSystem>();
                    if (weaponSystem != null)
                    {
                        weaponSystem.UpgradeLaser();
                        UIManager.Instance?.ShowMessage("Weapon Upgraded!");
                    }
                    break;
                    
                case PowerUpType.Missiles:
                    weaponSystem = player.GetComponent<Player.PlayerWeaponSystem>();
                    if (weaponSystem != null)
                    {
                        weaponSystem.AddMissiles(5);
                        UIManager.Instance?.ShowMessage("+5 Missiles!");
                    }
                    break;
                    
                case PowerUpType.SpeedBoost:
                    // Could implement a temporary speed boost
                    UIManager.Instance?.ShowMessage("Speed Boost!");
                    break;
                    
                case PowerUpType.ScoreMultiplier:
                    GameManager.Instance?.ActivateScoreMultiplier(2f, 10f);
                    UIManager.Instance?.ShowMessage("Score Multiplier x2!");
                    break;
            }
        }

        private void ShowCollectEffect()
        {
            if (collectEffect != null)
            {
                GameObject effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
                Destroy(effect, 2f);
            }
        }

        private void PlayCollectSound()
        {
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }
        }
    }

    public enum PowerUpType
    {
        Health,
        Shield,
        WeaponUpgrade,
        Missiles,
        SpeedBoost,
        ScoreMultiplier
    }
}

