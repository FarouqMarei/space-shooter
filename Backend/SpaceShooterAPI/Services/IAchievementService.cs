using SpaceShooterAPI.Models;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Interface for achievement service
    /// </summary>
    public interface IAchievementService
    {
        Task<IEnumerable<Achievement>> GetAllAchievementsAsync();
        Task<IEnumerable<Achievement>> GetPlayerAchievementsAsync(string playerId);
        Task UnlockAchievementAsync(string playerId, int achievementId);
        Task<bool> HasAchievementAsync(string playerId, int achievementId);
    }
}

