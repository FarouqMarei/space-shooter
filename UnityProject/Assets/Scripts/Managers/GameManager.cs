using UnityEngine;
using System;
using System.Collections;

namespace SpaceShooter
{
    /// <summary>
    /// Core game manager handling game state, score, progression
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance;
        
        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.MainMenu;
        [SerializeField] private bool isPaused = false;
        
        [Header("Player Stats")]
        [SerializeField] private int currentScore = 0;
        [SerializeField] private int currentExperience = 0;
        [SerializeField] private int playerLevel = 1;
        [SerializeField] private int experienceToNextLevel = 100;
        
        [Header("Score Settings")]
        [SerializeField] private float scoreMultiplier = 1f;
        [SerializeField] private float multiplierDuration = 0f;
        
        [Header("Game Settings")]
        [SerializeField] private int playerLives = 3;
        [SerializeField] private int currentLives;
        
        private Galaxy.GalaxyGenerator _galaxyGenerator;
        private Player.PlayerHealth _playerHealth;
        
        public GameState CurrentState => currentState;
        public int CurrentScore => currentScore;
        public int CurrentExperience => currentExperience;
        public int PlayerLevel => playerLevel;
        public int CurrentLives => currentLives;
        public float ScoreMultiplier => scoreMultiplier;
        
        public event Action<int> OnScoreChanged;
        public event Action<int, int> OnExperienceChanged;
        public event Action<int> OnLevelUp;
        public event Action<int> OnLivesChanged;
        public event Action<GameState> OnGameStateChanged;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            currentLives = playerLives;
        }

        private void Start()
        {
            _galaxyGenerator = FindObjectOfType<Galaxy.GalaxyGenerator>();
            
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _playerHealth = playerObject.GetComponent<Player.PlayerHealth>();
                if (_playerHealth != null)
                {
                    _playerHealth.OnPlayerDeath += HandlePlayerDeath;
                }
            }
        }

        private void Update()
        {
            // Update score multiplier
            if (multiplierDuration > 0)
            {
                multiplierDuration -= Time.deltaTime;
                if (multiplierDuration <= 0)
                {
                    scoreMultiplier = 1f;
                }
            }
            
            // Handle pause input
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentState == GameState.Playing)
                {
                    TogglePause();
                }
            }
        }

        public void StartGame()
        {
            currentScore = 0;
            currentExperience = 0;
            playerLevel = 1;
            currentLives = playerLives;
            scoreMultiplier = 1f;
            
            SetGameState(GameState.Playing);
            
            if (_galaxyGenerator != null)
            {
                _galaxyGenerator.LoadSector(0);
            }
            
            OnScoreChanged?.Invoke(currentScore);
            OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);
            OnLivesChanged?.Invoke(currentLives);
        }

        public void AddScore(int points)
        {
            int finalPoints = Mathf.RoundToInt(points * scoreMultiplier);
            currentScore += finalPoints;
            OnScoreChanged?.Invoke(currentScore);
            
            // Save to backend
            SaveProgress();
        }

        public void AddExperience(int exp)
        {
            currentExperience += exp;
            OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);
            
            // Check for level up
            while (currentExperience >= experienceToNextLevel)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            currentExperience -= experienceToNextLevel;
            playerLevel++;
            experienceToNextLevel = Mathf.RoundToInt(experienceToNextLevel * 1.5f);
            
            OnLevelUp?.Invoke(playerLevel);
            OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);
            
            UIManager.Instance?.ShowMessage($"Level Up! Now Level {playerLevel}");
            
            // Apply level up bonuses
            ApplyLevelUpBonus();
        }

        private void ApplyLevelUpBonus()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                var playerHealth = playerObject.GetComponent<Player.PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.UpgradeMaxHealth(10f);
                    playerHealth.Heal(playerHealth.MaxHealth); // Full heal on level up
                }
            }
        }

        public void ActivateScoreMultiplier(float multiplier, float duration)
        {
            scoreMultiplier = multiplier;
            multiplierDuration = duration;
        }

        public void OnBossDefeated()
        {
            UIManager.Instance?.ShowMessage("Boss Defeated!");
            
            // Progress to next sector after delay
            StartCoroutine(ProgressToNextSector(3f));
        }

        public void OnGalaxyCompleted()
        {
            UIManager.Instance?.ShowMessage("Galaxy Completed! Victory!");
            SetGameState(GameState.Victory);
        }

        private IEnumerator ProgressToNextSector(float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (_galaxyGenerator != null)
            {
                _galaxyGenerator.NextSector();
            }
        }

        private void HandlePlayerDeath()
        {
            currentLives--;
            OnLivesChanged?.Invoke(currentLives);
            
            if (currentLives > 0)
            {
                // Respawn player
                StartCoroutine(RespawnPlayer(2f));
            }
            else
            {
                // Game over
                GameOver();
            }
        }

        private IEnumerator RespawnPlayer(float delay)
        {
            yield return new WaitForSeconds(delay);
            
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerObject.transform.position = Vector3.zero;
                playerObject.SetActive(true);
                
                var playerHealth = playerObject.GetComponent<Player.PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.Heal(playerHealth.MaxHealth);
                }
            }
        }

        private void GameOver()
        {
            SetGameState(GameState.GameOver);
            UIManager.Instance?.ShowGameOverScreen();
            
            // Save final score to backend
            SaveFinalScore();
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
            
            if (isPaused)
            {
                UIManager.Instance?.ShowPauseMenu();
            }
            else
            {
                UIManager.Instance?.HidePauseMenu();
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            isPaused = false;
            
            // Reload scene or reset game
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            isPaused = false;
            SetGameState(GameState.MainMenu);
            
            // Load main menu scene
            // UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        private void SetGameState(GameState newState)
        {
            currentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }

        // Backend integration methods
        private void SaveProgress()
        {
            if (Backend.BackendManager.Instance != null)
            {
                Backend.BackendManager.Instance.SavePlayerProgress(currentScore, playerLevel, _galaxyGenerator?.CurrentSectorIndex ?? 0);
            }
        }

        private void SaveFinalScore()
        {
            if (Backend.BackendManager.Instance != null)
            {
                Backend.BackendManager.Instance.SubmitHighScore(currentScore);
            }
        }
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Victory
    }
}

