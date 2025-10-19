using UnityEngine;
using System.Collections.Generic;

namespace SpaceShooter.Galaxy
{
    /// <summary>
    /// Procedurally generates galaxy sectors with enemies, obstacles, and stations
    /// </summary>
    public class GalaxyGenerator : MonoBehaviour
    {
        [Header("Galaxy Settings")]
        [SerializeField] private int totalSectors = 10;
        [SerializeField] private int currentSectorIndex = 0;
        [SerializeField] private Vector2 sectorSize = new Vector2(50f, 50f);
        
        [Header("Generation Settings")]
        [SerializeField] private int minEnemiesPerSector = 5;
        [SerializeField] private int maxEnemiesPerSector = 15;
        [SerializeField] private int minAsteroidsPerSector = 10;
        [SerializeField] private int maxAsteroidsPerSector = 30;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject[] enemyPrefabs;
        [SerializeField] private GameObject[] asteroidPrefabs;
        [SerializeField] private GameObject spaceStationPrefab;
        [SerializeField] private GameObject bossPrefab;
        
        [Header("Spawn Zones")]
        [SerializeField] private float minDistanceFromPlayer = 10f;
        [SerializeField] private float edgeBuffer = 5f;
        
        private List<SectorData> _galaxySectors = new List<SectorData>();
        private SectorData _currentSector;
        private Transform _player;
        private System.Random _random;

        public int CurrentSectorIndex => currentSectorIndex;
        public int TotalSectors => totalSectors;
        public SectorData CurrentSector => _currentSector;

        private void Awake()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _player = playerObject.transform;
            }
        }

        private void Start()
        {
            GenerateGalaxy();
            LoadSector(0);
        }

        public void GenerateGalaxy()
        {
            _random = new System.Random();
            _galaxySectors.Clear();
            
            for (int i = 0; i < totalSectors; i++)
            {
                SectorData sector = new SectorData
                {
                    sectorIndex = i,
                    sectorName = $"Sector {i + 1}",
                    difficulty = 1 + (i * 0.5f),
                    hasBoss = (i + 1) % 3 == 0, // Every 3rd sector has a boss
                    hasSpaceStation = i % 2 == 0, // Every other sector has a station
                    enemyCount = Random.Range(minEnemiesPerSector, maxEnemiesPerSector + 1),
                    asteroidCount = Random.Range(minAsteroidsPerSector, maxAsteroidsPerSector + 1),
                    seed = _random.Next()
                };
                
                _galaxySectors.Add(sector);
            }
            
            Debug.Log($"Generated galaxy with {totalSectors} sectors");
        }

        public void LoadSector(int sectorIndex)
        {
            if (sectorIndex < 0 || sectorIndex >= _galaxySectors.Count)
            {
                Debug.LogWarning($"Invalid sector index: {sectorIndex}");
                return;
            }
            
            // Clear current sector
            ClearCurrentSector();
            
            // Load new sector
            _currentSector = _galaxySectors[sectorIndex];
            currentSectorIndex = sectorIndex;
            
            // Set random seed for consistent generation
            Random.InitState(_currentSector.seed);
            
            // Generate sector content
            SpawnAsteroids();
            SpawnEnemies();
            
            if (_currentSector.hasSpaceStation)
            {
                SpawnSpaceStation();
            }
            
            if (_currentSector.hasBoss)
            {
                SpawnBoss();
            }
            
            // Notify UI
            UIManager.Instance?.UpdateSectorInfo(_currentSector.sectorName, sectorIndex + 1, totalSectors);
            
            Debug.Log($"Loaded {_currentSector.sectorName} (Difficulty: {_currentSector.difficulty})");
        }

        private void SpawnAsteroids()
        {
            if (asteroidPrefabs.Length == 0) return;
            
            for (int i = 0; i < _currentSector.asteroidCount; i++)
            {
                Vector2 spawnPos = GetRandomSpawnPosition();
                GameObject asteroidPrefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
                
                GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
                asteroid.transform.SetParent(transform);
                
                // Random scale variation
                float scale = Random.Range(0.5f, 2f);
                asteroid.transform.localScale = Vector3.one * scale;
                
                // Random rotation
                Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.angularVelocity = Random.Range(-50f, 50f);
                    rb.velocity = Random.insideUnitCircle * Random.Range(0.5f, 2f);
                }
            }
        }

        private void SpawnEnemies()
        {
            if (enemyPrefabs.Length == 0) return;
            
            int enemyCount = Mathf.RoundToInt(_currentSector.enemyCount * _currentSector.difficulty);
            
            for (int i = 0; i < enemyCount; i++)
            {
                Vector2 spawnPos = GetRandomSpawnPosition();
                
                // Select enemy type based on difficulty
                GameObject enemyPrefab = SelectEnemyPrefab(_currentSector.difficulty);
                
                GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                enemy.transform.SetParent(transform);
                
                // Scale enemy stats based on difficulty
                var enemyShip = enemy.GetComponent<Enemy.EnemyShip>();
                if (enemyShip != null)
                {
                    // Enemies get stronger in later sectors
                    float healthMultiplier = 1f + (_currentSector.difficulty * 0.3f);
                    // Health will be scaled by the difficulty
                }
            }
        }

        private GameObject SelectEnemyPrefab(float difficulty)
        {
            if (enemyPrefabs.Length == 0) return null;
            
            // Higher difficulty increases chance of stronger enemies
            float roll = Random.value;
            
            if (difficulty < 2f)
            {
                // Early sectors: mostly basic enemies
                return enemyPrefabs[0];
            }
            else if (difficulty < 4f)
            {
                // Mid sectors: mix of basic and advanced
                return enemyPrefabs[Random.Range(0, Mathf.Min(2, enemyPrefabs.Length))];
            }
            else
            {
                // Late sectors: any enemy type
                return enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            }
        }

        private void SpawnSpaceStation()
        {
            if (spaceStationPrefab == null) return;
            
            Vector2 spawnPos = GetRandomSpawnPosition();
            GameObject station = Instantiate(spaceStationPrefab, spawnPos, Quaternion.identity);
            station.transform.SetParent(transform);
        }

        private void SpawnBoss()
        {
            if (bossPrefab == null) return;
            
            // Spawn boss at a specific location (center-top of sector)
            Vector2 spawnPos = new Vector2(0, sectorSize.y * 0.3f);
            GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
            boss.transform.SetParent(transform);
            
            UIManager.Instance?.ShowMessage("WARNING: Boss Detected!");
        }

        private Vector2 GetRandomSpawnPosition()
        {
            Vector2 spawnPos;
            int maxAttempts = 10;
            int attempts = 0;
            
            do
            {
                float x = Random.Range(-sectorSize.x / 2 + edgeBuffer, sectorSize.x / 2 - edgeBuffer);
                float y = Random.Range(-sectorSize.y / 2 + edgeBuffer, sectorSize.y / 2 - edgeBuffer);
                spawnPos = new Vector2(x, y);
                attempts++;
            }
            while (_player != null && 
                   Vector2.Distance(spawnPos, _player.position) < minDistanceFromPlayer && 
                   attempts < maxAttempts);
            
            return spawnPos;
        }

        private void ClearCurrentSector()
        {
            // Destroy all children (current sector content)
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }

        public void NextSector()
        {
            if (currentSectorIndex < totalSectors - 1)
            {
                LoadSector(currentSectorIndex + 1);
            }
            else
            {
                // Galaxy completed
                GameManager.Instance?.OnGalaxyCompleted();
            }
        }

        public void PreviousSector()
        {
            if (currentSectorIndex > 0)
            {
                LoadSector(currentSectorIndex - 1);
            }
        }
    }

    [System.Serializable]
    public class SectorData
    {
        public int sectorIndex;
        public string sectorName;
        public float difficulty;
        public bool hasBoss;
        public bool hasSpaceStation;
        public int enemyCount;
        public int asteroidCount;
        public int seed;
    }
}

