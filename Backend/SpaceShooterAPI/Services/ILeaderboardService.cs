using SpaceShooterAPI.Models;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Interface for leaderboard service
    /// </summary>
    public interface ILeaderboardService
    {
        Task SubmitHighScoreAsync(HighScore highScore);
        Task<IEnumerable<HighScore>> GetTopScoresAsync(int count);
        Task<int?> GetPlayerRankAsync(string playerId);
        Task<IEnumerable<HighScore>> GetSectorLeaderboardAsync(int sectorId, int count);
        Task<IEnumerable<HighScore>> GetPlayerHighScoresAsync(string playerId);
    }
}

