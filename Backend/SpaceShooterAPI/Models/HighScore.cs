using System;
using System.ComponentModel.DataAnnotations;

namespace SpaceShooterAPI.Models
{
    /// <summary>
    /// High score entry for leaderboard
    /// </summary>
    public class HighScore
    {
        [Key]
        public int HighScoreId { get; set; }

        [Required]
        public string PlayerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PlayerName { get; set; }

        [Required]
        public int Score { get; set; }

        public int SectorReached { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        public int EnemiesDefeated { get; set; } = 0;

        public int BossesDefeated { get; set; } = 0;

        public float PlayTime { get; set; } = 0f;
    }
}

