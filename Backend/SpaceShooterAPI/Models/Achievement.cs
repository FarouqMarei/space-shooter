using System;
using System.ComponentModel.DataAnnotations;

namespace SpaceShooterAPI.Models
{
    /// <summary>
    /// Achievement definition
    /// </summary>
    public class Achievement
    {
        [Key]
        public int AchievementId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AchievementName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public int RewardPoints { get; set; } = 0;

        public string IconUrl { get; set; }
    }

    /// <summary>
    /// Tracks which achievements a player has unlocked
    /// </summary>
    public class PlayerAchievement
    {
        [Key]
        public int PlayerAchievementId { get; set; }

        [Required]
        public string PlayerId { get; set; }

        [Required]
        public int AchievementId { get; set; }

        public DateTime UnlockedDate { get; set; } = DateTime.UtcNow;
    }
}

