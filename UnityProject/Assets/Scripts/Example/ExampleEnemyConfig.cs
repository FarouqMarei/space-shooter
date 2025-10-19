using UnityEngine;
using SpaceShooter.Enemy;

namespace SpaceShooter.Example
{
    /// <summary>
    /// Example configuration data for different enemy types
    /// Use this as a template for creating enemy prefabs
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "SpaceShooter/Enemy Configuration")]
    public class ExampleEnemyConfig : ScriptableObject
    {
        [Header("Basic Stats")]
        public EnemyType enemyType;
        public string enemyName;
        public float health;
        public int scoreValue;
        public int experienceValue;
        
        [Header("Movement")]
        public float moveSpeed;
        public float rotationSpeed;
        public AIBehavior behavior;
        
        [Header("Combat")]
        public float detectionRange;
        public float attackRange;
        public float fireRate;
        public float projectileDamage;
        
        [Header("Visuals")]
        public Sprite enemySprite;
        public Color shipColor = Color.white;
        public float scale = 1f;
        
        /// <summary>
        /// Example configurations for testing
        /// </summary>
        public static ExampleEnemyConfig CreateScoutConfig()
        {
            var config = CreateInstance<ExampleEnemyConfig>();
            config.enemyType = EnemyType.Scout;
            config.enemyName = "Scout Fighter";
            config.health = 30f;
            config.scoreValue = 50;
            config.experienceValue = 5;
            config.moveSpeed = 8f;
            config.rotationSpeed = 150f;
            config.behavior = AIBehavior.Patrol;
            config.detectionRange = 12f;
            config.attackRange = 6f;
            config.fireRate = 1.5f;
            config.projectileDamage = 5f;
            config.scale = 0.8f;
            return config;
        }
        
        public static ExampleEnemyConfig CreateFighterConfig()
        {
            var config = CreateInstance<ExampleEnemyConfig>();
            config.enemyType = EnemyType.Fighter;
            config.enemyName = "Combat Fighter";
            config.health = 60f;
            config.scoreValue = 100;
            config.experienceValue = 10;
            config.moveSpeed = 6f;
            config.rotationSpeed = 120f;
            config.behavior = AIBehavior.Aggressive;
            config.detectionRange = 15f;
            config.attackRange = 7f;
            config.fireRate = 1f;
            config.projectileDamage = 10f;
            config.scale = 1f;
            return config;
        }
        
        public static ExampleEnemyConfig CreateHeavyConfig()
        {
            var config = CreateInstance<ExampleEnemyConfig>();
            config.enemyType = EnemyType.Heavy;
            config.enemyName = "Heavy Cruiser";
            config.health = 150f;
            config.scoreValue = 250;
            config.experienceValue = 25;
            config.moveSpeed = 3f;
            config.rotationSpeed = 60f;
            config.behavior = AIBehavior.Guard;
            config.detectionRange = 20f;
            config.attackRange = 10f;
            config.fireRate = 0.5f;
            config.projectileDamage = 20f;
            config.scale = 1.5f;
            return config;
        }
        
        public static ExampleEnemyConfig CreateBomberConfig()
        {
            var config = CreateInstance<ExampleEnemyConfig>();
            config.enemyType = EnemyType.Bomber;
            config.enemyName = "Missile Bomber";
            config.health = 80f;
            config.scoreValue = 150;
            config.experienceValue = 15;
            config.moveSpeed = 4f;
            config.rotationSpeed = 80f;
            config.behavior = AIBehavior.Patrol;
            config.detectionRange = 18f;
            config.attackRange = 12f;
            config.fireRate = 2f;
            config.projectileDamage = 15f;
            config.scale = 1.2f;
            return config;
        }
    }
}

