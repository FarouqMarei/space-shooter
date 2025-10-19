using UnityEngine;

namespace SpaceShooter.Example
{
    /// <summary>
    /// Helper script to quickly set up a test scene for development
    /// Attach this to an empty GameObject to auto-generate essential game objects
    /// </summary>
    public class TestSceneSetup : MonoBehaviour
    {
        [Header("Auto-Setup Options")]
        [SerializeField] private bool createPlayer = true;
        [SerializeField] private bool createCamera = true;
        [SerializeField] private bool createManagers = true;
        [SerializeField] private bool createStarfield = true;
        [SerializeField] private bool createTestEnemies = true;
        [SerializeField] private bool createTestAsteroids = true;
        
        [Header("Test Enemy Settings")]
        [SerializeField] private int testEnemyCount = 3;
        [SerializeField] private float enemySpawnRadius = 10f;

        private void Start()
        {
            SetupTestScene();
        }

        [ContextMenu("Setup Test Scene")]
        public void SetupTestScene()
        {
            Debug.Log("Setting up test scene...");
            
            if (createCamera && Camera.main == null)
            {
                CreateCamera();
            }
            
            if (createManagers)
            {
                CreateManagers();
            }
            
            if (createPlayer)
            {
                CreatePlayer();
            }
            
            if (createStarfield)
            {
                CreateStarfield();
            }
            
            if (createTestEnemies)
            {
                CreateTestEnemies();
            }
            
            if (createTestAsteroids)
            {
                CreateTestAsteroids();
            }
            
            Debug.Log("Test scene setup complete!");
        }

        private void CreateCamera()
        {
            GameObject cameraObj = new GameObject("Main Camera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cameraObj.tag = "MainCamera";
            cameraObj.transform.position = new Vector3(0, 0, -10);
            
            // Add audio listener
            cameraObj.AddComponent<AudioListener>();
            
            Debug.Log("Created Main Camera");
        }

        private void CreatePlayer()
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Default");
            
            // Add visual representation
            SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
            renderer.color = Color.cyan;
            renderer.sprite = CreateTriangleSprite();
            
            // Add physics
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.drag = 0.5f;
            rb.angularDrag = 1f;
            
            CircleCollider2D collider = player.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;
            
            // Add player components
            player.AddComponent<Player.PlayerController>();
            player.AddComponent<Player.PlayerHealth>();
            player.AddComponent<Player.PlayerWeaponSystem>();
            
            // Add input manager
            player.AddComponent<Input.InputManager>();
            
            player.transform.position = Vector3.zero;
            
            Debug.Log("Created Player");
        }

        private void CreateManagers()
        {
            // Game Manager
            GameObject gameManagerObj = new GameObject("GameManager");
            gameManagerObj.AddComponent<GameManager>();
            
            // UI Manager
            GameObject uiManagerObj = new GameObject("UIManager");
            uiManagerObj.AddComponent<UIManager>();
            
            // Backend Manager
            GameObject backendManagerObj = new GameObject("BackendManager");
            backendManagerObj.AddComponent<Backend.BackendManager>();
            
            // Galaxy Generator
            GameObject galaxyGeneratorObj = new GameObject("GalaxyGenerator");
            galaxyGeneratorObj.AddComponent<Galaxy.GalaxyGenerator>();
            
            Debug.Log("Created Managers");
        }

        private void CreateStarfield()
        {
            GameObject starfieldObj = new GameObject("Starfield");
            starfieldObj.AddComponent<Effects.Starfield>();
            
            Debug.Log("Created Starfield");
        }

        private void CreateTestEnemies()
        {
            for (int i = 0; i < testEnemyCount; i++)
            {
                GameObject enemy = new GameObject($"TestEnemy_{i + 1}");
                enemy.tag = "Enemy";
                
                // Visual
                SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
                renderer.color = Color.red;
                renderer.sprite = CreateTriangleSprite();
                
                // Physics
                Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0;
                
                CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>();
                collider.radius = 0.5f;
                
                // Enemy components
                var enemyShip = enemy.AddComponent<Enemy.EnemyShip>();
                enemyShip.Initialize(Enemy.EnemyType.Fighter, 50f, 100, 10);
                
                enemy.AddComponent<Enemy.EnemyAI>();
                
                // Random position around spawn radius
                float angle = (i / (float)testEnemyCount) * 360f * Mathf.Deg2Rad;
                Vector3 position = new Vector3(
                    Mathf.Cos(angle) * enemySpawnRadius,
                    Mathf.Sin(angle) * enemySpawnRadius,
                    0
                );
                enemy.transform.position = position;
            }
            
            Debug.Log($"Created {testEnemyCount} test enemies");
        }

        private void CreateTestAsteroids()
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject asteroid = new GameObject($"TestAsteroid_{i + 1}");
                asteroid.tag = "Obstacle";
                
                // Visual
                SpriteRenderer renderer = asteroid.AddComponent<SpriteRenderer>();
                renderer.color = Color.gray;
                renderer.sprite = CreateHexagonSprite();
                
                // Physics
                Rigidbody2D rb = asteroid.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0;
                rb.mass = 10f;
                
                CircleCollider2D collider = asteroid.AddComponent<CircleCollider2D>();
                collider.radius = 1f;
                
                // Asteroid component
                var asteroidComponent = asteroid.AddComponent<Environment.Asteroid>();
                
                // Random position
                Vector3 position = new Vector3(
                    Random.Range(-15f, 15f),
                    Random.Range(-10f, 10f),
                    0
                );
                asteroid.transform.position = position;
                
                // Random scale
                float scale = Random.Range(0.5f, 2f);
                asteroid.transform.localScale = Vector3.one * scale;
            }
            
            Debug.Log("Created 5 test asteroids");
        }

        private Sprite CreateTriangleSprite()
        {
            // Create a simple triangle texture for testing
            Texture2D texture = new Texture2D(64, 64);
            Color[] pixels = new Color[64 * 64];
            
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    // Simple triangle shape
                    if (y > 16 && x > 16 && x < 48 && y < 32 + (32 - x / 2))
                    {
                        pixels[y * 64 + x] = Color.white;
                    }
                    else
                    {
                        pixels[y * 64 + x] = Color.clear;
                    }
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }

        private Sprite CreateHexagonSprite()
        {
            // Create a simple hexagon texture for testing
            Texture2D texture = new Texture2D(64, 64);
            Color[] pixels = new Color[64 * 64];
            
            Vector2 center = new Vector2(32, 32);
            
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance < 28)
                    {
                        pixels[y * 64 + x] = Color.white;
                    }
                    else
                    {
                        pixels[y * 64 + x] = Color.clear;
                    }
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }
    }
}

