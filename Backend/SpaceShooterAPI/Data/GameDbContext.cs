using Microsoft.EntityFrameworkCore;
using SpaceShooterAPI.Models;

namespace SpaceShooterAPI.Data
{
    /// <summary>
    /// Entity Framework database context for game data
    /// </summary>
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
        {
        }

        public DbSet<Player> Players { get; set; }
        public DbSet<HighScore> HighScores { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<PlayerAchievement> PlayerAchievements { get; set; }
        public DbSet<ShipUpgrade> ShipUpgrades { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Player configuration
            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasKey(e => e.PlayerId);
                entity.HasIndex(e => e.PlayerName);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // HighScore configuration
            modelBuilder.Entity<HighScore>(entity =>
            {
                entity.HasKey(e => e.HighScoreId);
                entity.HasIndex(e => e.Score).IsDescending();
                entity.Property(e => e.SubmittedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Achievement configuration
            modelBuilder.Entity<Achievement>(entity =>
            {
                entity.HasKey(e => e.AchievementId);
                entity.HasIndex(e => e.AchievementName).IsUnique();
            });

            // PlayerAchievement configuration (many-to-many)
            modelBuilder.Entity<PlayerAchievement>(entity =>
            {
                entity.HasKey(e => e.PlayerAchievementId);
                entity.HasIndex(e => new { e.PlayerId, e.AchievementId }).IsUnique();
                
                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne<Achievement>()
                    .WithMany()
                    .HasForeignKey(e => e.AchievementId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ShipUpgrade configuration
            modelBuilder.Entity<ShipUpgrade>(entity =>
            {
                entity.HasKey(e => e.UpgradeId);
                
                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // GameSession configuration
            modelBuilder.Entity<GameSession>(entity =>
            {
                entity.HasKey(e => e.SessionId);
                entity.Property(e => e.StartTime).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed initial achievements
            SeedAchievements(modelBuilder);
        }

        private void SeedAchievements(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Achievement>().HasData(
                new Achievement 
                { 
                    AchievementId = 1, 
                    AchievementName = "First Blood", 
                    Description = "Destroy your first enemy", 
                    RewardPoints = 10 
                },
                new Achievement 
                { 
                    AchievementId = 2, 
                    AchievementName = "Ace Pilot", 
                    Description = "Destroy 100 enemies", 
                    RewardPoints = 100 
                },
                new Achievement 
                { 
                    AchievementId = 3, 
                    AchievementName = "Boss Slayer", 
                    Description = "Defeat your first boss", 
                    RewardPoints = 50 
                },
                new Achievement 
                { 
                    AchievementId = 4, 
                    AchievementName = "Sector Master", 
                    Description = "Complete 5 sectors", 
                    RewardPoints = 200 
                },
                new Achievement 
                { 
                    AchievementId = 5, 
                    AchievementName = "Galaxy Explorer", 
                    Description = "Complete the entire galaxy", 
                    RewardPoints = 1000 
                },
                new Achievement 
                { 
                    AchievementId = 6, 
                    AchievementName = "Survivor", 
                    Description = "Complete a sector without taking damage", 
                    RewardPoints = 150 
                },
                new Achievement 
                { 
                    AchievementId = 7, 
                    AchievementName = "Collector", 
                    Description = "Collect 50 power-ups", 
                    RewardPoints = 75 
                }
            );
        }
    }
}

