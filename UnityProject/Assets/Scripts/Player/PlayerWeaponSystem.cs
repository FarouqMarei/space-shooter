using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace SpaceShooter.Player
{
    /// <summary>
    /// Manages player weapon systems including lasers, missiles, and special weapons
    /// </summary>
    public class PlayerWeaponSystem : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private GameObject laserPrefab;
        [SerializeField] private GameObject missilePrefab;
        [SerializeField] private Transform[] firePoints;
        
        [Header("Laser Settings")]
        [SerializeField] private float laserFireRate = 0.2f;
        [SerializeField] private float laserEnergyCost = 2f;
        [SerializeField] private int laserLevel = 1;
        [SerializeField] private int maxLaserLevel = 5;
        
        [Header("Missile Settings")]
        [SerializeField] private float missileFireRate = 1f;
        [SerializeField] private float missileEnergyCost = 15f;
        [SerializeField] private int maxMissiles = 10;
        [SerializeField] private int currentMissiles = 10;
        
        [Header("Special Weapon")]
        [SerializeField] private GameObject specialWeaponPrefab;
        [SerializeField] private float specialWeaponCooldown = 10f;
        [SerializeField] private float specialWeaponEnergyCost = 50f;
        
        [Header("Audio")]
        [SerializeField] private AudioClip laserSound;
        [SerializeField] private AudioClip missileSound;
        [SerializeField] private AudioClip specialWeaponSound;
        
        private float _nextLaserTime;
        private float _nextMissileTime;
        private float _nextSpecialWeaponTime;
        private PlayerController _playerController;
        private AudioSource _audioSource;
        
        public int LaserLevel => laserLevel;
        public int MaxLaserLevel => maxLaserLevel;
        public int CurrentMissiles => currentMissiles;
        public int MaxMissiles => maxMissiles;
        public float SpecialWeaponCooldown => Mathf.Max(0, _nextSpecialWeaponTime - Time.time);

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();
            _audioSource = GetComponent<AudioSource>();
            
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        public void FireLaser()
        {
            if (Time.time < _nextLaserTime) return;
            if (_playerController.CurrentEnergy < laserEnergyCost) return;
            
            _nextLaserTime = Time.time + laserFireRate;
            
            // Fire from all active fire points based on laser level
            int activeFirePoints = Mathf.Min(laserLevel, firePoints.Length);
            
            for (int i = 0; i < activeFirePoints; i++)
            {
                if (firePoints[i] != null)
                {
                    GameObject laser = Instantiate(laserPrefab, firePoints[i].position, firePoints[i].rotation);
                    
                    // Configure laser damage based on level
                    var projectile = laser.GetComponent<Projectile>();
                    if (projectile != null)
                    {
                        projectile.SetDamage(10 * laserLevel);
                    }
                }
            }
            
            PlaySound(laserSound);
            
            // Drain energy through a proper method if PlayerController exposes it
            // For now, we'll just check it in the condition
        }

        public void FireMissile()
        {
            if (Time.time < _nextMissileTime) return;
            if (currentMissiles <= 0) return;
            if (_playerController.CurrentEnergy < missileEnergyCost) return;
            
            _nextMissileTime = Time.time + missileFireRate;
            currentMissiles--;
            
            // Fire missile from first fire point
            if (firePoints.Length > 0 && firePoints[0] != null)
            {
                GameObject missile = Instantiate(missilePrefab, firePoints[0].position, firePoints[0].rotation);
                
                // Find nearest enemy for missile targeting
                GameObject nearestEnemy = FindNearestEnemy();
                if (nearestEnemy != null)
                {
                    var missileController = missile.GetComponent<HomingMissile>();
                    if (missileController != null)
                    {
                        missileController.SetTarget(nearestEnemy.transform);
                    }
                }
            }
            
            PlaySound(missileSound);
        }

        public void FireSpecialWeapon()
        {
            if (Time.time < _nextSpecialWeaponTime) return;
            if (_playerController.CurrentEnergy < specialWeaponEnergyCost) return;
            
            _nextSpecialWeaponTime = Time.time + specialWeaponCooldown;
            
            if (specialWeaponPrefab != null)
            {
                GameObject specialWeapon = Instantiate(specialWeaponPrefab, transform.position, Quaternion.identity);
                PlaySound(specialWeaponSound);
            }
        }

        public void UpgradeLaser()
        {
            if (laserLevel < maxLaserLevel)
            {
                laserLevel++;
            }
        }

        public void AddMissiles(int amount)
        {
            currentMissiles = Mathf.Min(currentMissiles + amount, maxMissiles);
        }

        private GameObject FindNearestEnemy()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            GameObject nearest = null;
            float minDistance = float.MaxValue;
            
            foreach (GameObject enemy in enemies)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = enemy;
                }
            }
            
            return nearest;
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

