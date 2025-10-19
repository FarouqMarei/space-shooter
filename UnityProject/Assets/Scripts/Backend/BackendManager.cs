using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Networking;

namespace SpaceShooter.Backend
{
    /// <summary>
    /// Manages communication with .NET Core backend API
    /// </summary>
    public class BackendManager : MonoBehaviour
    {
        private static BackendManager _instance;
        public static BackendManager Instance => _instance;
        
        [Header("Backend Settings")]
        [SerializeField] private string backendUrl = "http://localhost:5000/api";
        [SerializeField] private bool useBackend = true;
        
        [Header("Player Data")]
        [SerializeField] private string playerId;
        [SerializeField] private string playerName = "Player";
        
        private PlayerData _currentPlayerData;
        
        public string PlayerId => playerId;
        public PlayerData CurrentPlayerData => _currentPlayerData;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Generate or load player ID
            if (string.IsNullOrEmpty(playerId))
            {
                playerId = PlayerPrefs.GetString("PlayerId", Guid.NewGuid().ToString());
                PlayerPrefs.SetString("PlayerId", playerId);
            }
        }

        private void Start()
        {
            if (useBackend)
            {
                LoadPlayerData();
            }
        }

        public void LoadPlayerData()
        {
            StartCoroutine(LoadPlayerDataCoroutine());
        }

        private IEnumerator LoadPlayerDataCoroutine()
        {
            string url = $"{backendUrl}/player/{playerId}";
            
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    string jsonResponse = request.downloadHandler.text;
                    _currentPlayerData = JsonUtility.FromJson<PlayerData>(jsonResponse);
                    
                    Debug.Log($"Loaded player data for {_currentPlayerData.playerName}");
                }
                else
                {
                    Debug.LogWarning($"Failed to load player data: {request.error}");
                    
                    // Create new player if not found
                    if (request.responseCode == 404)
                    {
                        CreateNewPlayer();
                    }
                }
            }
        }

        public void CreateNewPlayer()
        {
            _currentPlayerData = new PlayerData
            {
                playerId = playerId,
                playerName = playerName,
                highScore = 0,
                totalPlayTime = 0,
                level = 1,
                currentSector = 0
            };
            
            StartCoroutine(SavePlayerDataCoroutine());
        }

        public void SavePlayerProgress(int score, int level, int currentSector)
        {
            if (!useBackend) return;
            
            if (_currentPlayerData == null)
            {
                _currentPlayerData = new PlayerData
                {
                    playerId = playerId,
                    playerName = playerName
                };
            }
            
            _currentPlayerData.currentScore = score;
            _currentPlayerData.level = level;
            _currentPlayerData.currentSector = currentSector;
            _currentPlayerData.lastPlayedDate = DateTime.UtcNow.ToString("o");
            
            StartCoroutine(SavePlayerDataCoroutine());
        }

        private IEnumerator SavePlayerDataCoroutine()
        {
            string url = $"{backendUrl}/player/save";
            string jsonData = JsonUtility.ToJson(_currentPlayerData);
            
            using (UnityWebRequest request = UnityWebRequest.Post(url, ""))
            {
                byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Player data saved successfully");
                }
                else
                {
                    Debug.LogError($"Failed to save player data: {request.error}");
                }
            }
        }

        public void SubmitHighScore(int score)
        {
            if (!useBackend) return;
            
            StartCoroutine(SubmitHighScoreCoroutine(score));
        }

        private IEnumerator SubmitHighScoreCoroutine(int score)
        {
            string url = $"{backendUrl}/leaderboard/submit";
            
            var scoreData = new HighScoreSubmission
            {
                playerId = playerId,
                playerName = playerName,
                score = score,
                sectorReached = GameManager.Instance?.CurrentSectorIndex ?? 0
            };
            
            string jsonData = JsonUtility.ToJson(scoreData);
            
            using (UnityWebRequest request = UnityWebRequest.Post(url, ""))
            {
                byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log($"High score submitted: {score}");
                }
                else
                {
                    Debug.LogError($"Failed to submit high score: {request.error}");
                }
            }
        }

        public void LoadLeaderboard(Action<LeaderboardEntry[]> callback)
        {
            StartCoroutine(LoadLeaderboardCoroutine(callback));
        }

        private IEnumerator LoadLeaderboardCoroutine(Action<LeaderboardEntry[]> callback)
        {
            string url = $"{backendUrl}/leaderboard/top/10";
            
            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    string jsonResponse = request.downloadHandler.text;
                    
                    // Parse array response
                    LeaderboardResponse response = JsonUtility.FromJson<LeaderboardResponse>("{\"entries\":" + jsonResponse + "}");
                    callback?.Invoke(response.entries);
                }
                else
                {
                    Debug.LogError($"Failed to load leaderboard: {request.error}");
                    callback?.Invoke(new LeaderboardEntry[0]);
                }
            }
        }
    }

    [Serializable]
    public class PlayerData
    {
        public string playerId;
        public string playerName;
        public int highScore;
        public int currentScore;
        public int level;
        public int currentSector;
        public float totalPlayTime;
        public string lastPlayedDate;
        public ShipUpgrades shipUpgrades;
    }

    [Serializable]
    public class ShipUpgrades
    {
        public int weaponLevel;
        public int healthLevel;
        public int shieldLevel;
        public int speedLevel;
    }

    [Serializable]
    public class HighScoreSubmission
    {
        public string playerId;
        public string playerName;
        public int score;
        public int sectorReached;
    }

    [Serializable]
    public class LeaderboardEntry
    {
        public int rank;
        public string playerName;
        public int score;
        public int sectorReached;
        public string date;
    }

    [Serializable]
    public class LeaderboardResponse
    {
        public LeaderboardEntry[] entries;
    }
}

