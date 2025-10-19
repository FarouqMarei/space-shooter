using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceShooter
{
    /// <summary>
    /// Manages all UI elements including HUD, menus, and displays
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance => _instance;
        
        [Header("HUD Elements")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private Slider shieldBar;
        [SerializeField] private Slider energyBar;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI sectorText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Slider experienceBar;
        
        [Header("Weapon Display")]
        [SerializeField] private TextMeshProUGUI missileCountText;
        [SerializeField] private TextMeshProUGUI weaponLevelText;
        [SerializeField] private Image specialWeaponCooldownFill;
        
        [Header("Boss UI")]
        [SerializeField] private GameObject bossHealthPanel;
        [SerializeField] private Slider bossHealthBar;
        [SerializeField] private TextMeshProUGUI bossNameText;
        
        [Header("Menus")]
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject gameOverScreen;
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        
        [Header("Message Display")]
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private float messageDuration = 3f;
        
        private float _messageTimer;
        private Player.PlayerHealth _playerHealth;
        private Player.PlayerController _playerController;
        private Player.PlayerWeaponSystem _playerWeaponSystem;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
        }

        private void Start()
        {
            // Find player components
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                _playerHealth = playerObject.GetComponent<Player.PlayerHealth>();
                _playerController = playerObject.GetComponent<Player.PlayerController>();
                _playerWeaponSystem = playerObject.GetComponent<Player.PlayerWeaponSystem>();
                
                // Subscribe to events
                if (_playerHealth != null)
                {
                    _playerHealth.OnHealthChanged += UpdateHealthBar;
                    _playerHealth.OnShieldChanged += UpdateShieldBar;
                }
            }
            
            // Subscribe to game manager events
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnLivesChanged += UpdateLives;
                GameManager.Instance.OnExperienceChanged += UpdateExperience;
                GameManager.Instance.OnLevelUp += UpdateLevel;
            }
            
            // Hide menus initially
            if (pauseMenu != null) pauseMenu.SetActive(false);
            if (gameOverScreen != null) gameOverScreen.SetActive(false);
            if (bossHealthPanel != null) bossHealthPanel.SetActive(false);
            if (messageText != null) messageText.gameObject.SetActive(false);
        }

        private void Update()
        {
            UpdateEnergyBar();
            UpdateWeaponDisplay();
            UpdateMessage();
        }

        private void UpdateHealthBar(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
        }

        private void UpdateShieldBar(float current, float max)
        {
            if (shieldBar != null)
            {
                shieldBar.maxValue = max;
                shieldBar.value = current;
            }
        }

        private void UpdateEnergyBar()
        {
            if (energyBar != null && _playerController != null)
            {
                energyBar.maxValue = _playerController.MaxEnergy;
                energyBar.value = _playerController.CurrentEnergy;
            }
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score:N0}";
            }
        }

        private void UpdateLives(int lives)
        {
            if (livesText != null)
            {
                livesText.text = $"Lives: {lives}";
            }
        }

        private void UpdateExperience(int current, int toNext)
        {
            if (experienceBar != null)
            {
                experienceBar.maxValue = toNext;
                experienceBar.value = current;
            }
        }

        private void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Level {level}";
            }
        }

        private void UpdateWeaponDisplay()
        {
            if (_playerWeaponSystem != null)
            {
                if (missileCountText != null)
                {
                    missileCountText.text = $"Missiles: {_playerWeaponSystem.CurrentMissiles}";
                }
                
                if (weaponLevelText != null)
                {
                    weaponLevelText.text = $"Weapon Lv.{_playerWeaponSystem.LaserLevel}";
                }
                
                if (specialWeaponCooldownFill != null)
                {
                    float cooldown = _playerWeaponSystem.SpecialWeaponCooldown;
                    specialWeaponCooldownFill.fillAmount = cooldown > 0 ? 0 : 1;
                }
            }
        }

        public void UpdateSectorInfo(string sectorName, int current, int total)
        {
            if (sectorText != null)
            {
                sectorText.text = $"{sectorName} ({current}/{total})";
            }
        }

        public void ShowBossHealthBar(string bossName, float currentHealth, float maxHealth)
        {
            if (bossHealthPanel != null)
            {
                bossHealthPanel.SetActive(true);
            }
            
            if (bossNameText != null)
            {
                bossNameText.text = bossName;
            }
            
            UpdateBossHealthBar(currentHealth, maxHealth);
        }

        public void UpdateBossHealthBar(float current, float max)
        {
            if (bossHealthBar != null)
            {
                bossHealthBar.maxValue = max;
                bossHealthBar.value = current;
            }
        }

        public void HideBossHealthBar()
        {
            if (bossHealthPanel != null)
            {
                bossHealthPanel.SetActive(false);
            }
        }

        public void ShowMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
                messageText.gameObject.SetActive(true);
                _messageTimer = messageDuration;
            }
        }

        private void UpdateMessage()
        {
            if (_messageTimer > 0)
            {
                _messageTimer -= Time.deltaTime;
                
                if (_messageTimer <= 0 && messageText != null)
                {
                    messageText.gameObject.SetActive(false);
                }
            }
        }

        public void ShowPauseMenu()
        {
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(true);
            }
        }

        public void HidePauseMenu()
        {
            if (pauseMenu != null)
            {
                pauseMenu.SetActive(false);
            }
        }

        public void ShowGameOverScreen()
        {
            if (gameOverScreen != null)
            {
                gameOverScreen.SetActive(true);
                
                if (finalScoreText != null && GameManager.Instance != null)
                {
                    finalScoreText.text = $"Final Score: {GameManager.Instance.CurrentScore:N0}";
                }
            }
        }

        // Button callbacks
        public void OnResumeButton()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TogglePause();
            }
        }

        public void OnRestartButton()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
        }

        public void OnMainMenuButton()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMainMenu();
            }
        }

        public void OnStartGameButton()
        {
            if (mainMenu != null)
            {
                mainMenu.SetActive(false);
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartGame();
            }
        }

        public void OnQuitButton()
        {
            Application.Quit();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}

