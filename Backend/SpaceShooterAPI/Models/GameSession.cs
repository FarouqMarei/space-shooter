using System;
using System.ComponentModel.DataAnnotations;

namespace SpaceShooterAPI.Models
{
    /// <summary>
    /// Tracks individual game sessions for analytics
    /// </summary>
    public class GameSession
    {
        [Key]
        public int SessionId { get; set; }

        [Required]
        public string PlayerId { get; set; }

        public DateTime StartTime { get; set; } = DateTime.UtcNow;

        public DateTime? EndTime { get; set; }

        public int FinalScore { get; set; } = 0;

        public int SectorReached { get; set; } = 0;

        public int EnemiesDefeated { get; set; } = 0;

        public int BossesDefeated { get; set; } = 0;

        public int PowerUpsCollected { get; set; } = 0;

        public int Deaths { get; set; } = 0;

        public float PlayDuration { get; set; } = 0f;

        public bool Completed { get; set; } = false;
    }
}

