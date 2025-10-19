using Microsoft.EntityFrameworkCore;
using SpaceShooterAPI.Data;
using SpaceShooterAPI.Models;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Service for managing player achievements
    /// </summary>
    public class AchievementService : IAchievementService
    {
        private readonly GameDbContext _context;
        private readonly ILogger<AchievementService> _logger;

        public AchievementService(GameDbContext context, ILogger<AchievementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Achievement>> GetAllAchievementsAsync()
        {
            return await _context.Achievements.ToListAsync();
        }

        public async Task<IEnumerable<Achievement>> GetPlayerAchievementsAsync(string playerId)
        {
            var playerAchievementIds = await _context.PlayerAchievements
                .Where(pa => pa.PlayerId == playerId)
                .Select(pa => pa.AchievementId)
                .ToListAsync();

            return await _context.Achievements
                .Where(a => playerAchievementIds.Contains(a.AchievementId))
                .ToListAsync();
        }

        public async Task UnlockAchievementAsync(string playerId, int achievementId)
        {
            // Check if already unlocked
            var existing = await _context.PlayerAchievements
                .FirstOrDefaultAsync(pa => pa.PlayerId == playerId && pa.AchievementId == achievementId);

            if (existing != null)
            {
                return; // Already unlocked
            }

            var playerAchievement = new PlayerAchievement
            {
                PlayerId = playerId,
                AchievementId = achievementId,
                UnlockedDate = DateTime.UtcNow
            };

            _context.PlayerAchievements.Add(playerAchievement);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Achievement unlocked: {PlayerId} - Achievement {AchievementId}", playerId, achievementId);
        }

        public async Task<bool> HasAchievementAsync(string playerId, int achievementId)
        {
            return await _context.PlayerAchievements
                .AnyAsync(pa => pa.PlayerId == playerId && pa.AchievementId == achievementId);
        }
    }
}

