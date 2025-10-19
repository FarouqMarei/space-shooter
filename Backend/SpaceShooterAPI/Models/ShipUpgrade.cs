using System;
using System.ComponentModel.DataAnnotations;

namespace SpaceShooterAPI.Models
{
    /// <summary>
    /// Ship upgrade purchase history
    /// </summary>
    public class ShipUpgrade
    {
        [Key]
        public int UpgradeId { get; set; }

        [Required]
        public string PlayerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string UpgradeType { get; set; } // Weapon, Health, Shield, Speed

        public int UpgradeLevel { get; set; }

        public int Cost { get; set; }

        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    }
}

