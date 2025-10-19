using System;
using System.ComponentModel.DataAnnotations;

namespace SpaceShooterAPI.Models
{
    /// <summary>
    /// Player entity representing a game player
    /// </summary>
    public class Player
    {
        [Key]
        public string PlayerId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [MaxLength(50)]
        public string PlayerName { get; set; } = "Player";

        public int HighScore { get; set; } = 0;
        
        public int CurrentScore { get; set; } = 0;

        public int Level { get; set; } = 1;

        public int CurrentSector { get; set; } = 0;

        public float TotalPlayTime { get; set; } = 0f;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? LastPlayedDate { get; set; }

        public int TotalEnemiesDefeated { get; set; } = 0;

        public int TotalBossesDefeated { get; set; } = 0;

        public int TotalDeaths { get; set; } = 0;

        public int PowerUpsCollected { get; set; } = 0;

        // Upgrade levels
        public int WeaponLevel { get; set; } = 1;
        public int HealthLevel { get; set; } = 1;
        public int ShieldLevel { get; set; } = 1;
        public int SpeedLevel { get; set; } = 1;
    }
}

