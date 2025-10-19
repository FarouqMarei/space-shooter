using Microsoft.EntityFrameworkCore;
using SpaceShooterAPI.Data;
using SpaceShooterAPI.Models;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Service for managing leaderboard and high scores
    /// </summary>
    public class LeaderboardService : ILeaderboardService
    {
        private readonly GameDbContext _context;
        private readonly ILogger<LeaderboardService> _logger;

        public LeaderboardService(GameDbContext context, ILogger<LeaderboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SubmitHighScoreAsync(HighScore highScore)
        {
            highScore.SubmittedDate = DateTime.UtcNow;

            _context.HighScores.Add(highScore);
            await _context.SaveChangesAsync();

            // Update player's high score if this is better
            var player = await _context.Players.FindAsync(highScore.PlayerId);
            if (player != null && highScore.Score > player.HighScore)
            {
                player.HighScore = highScore.Score;
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("High score submitted: {PlayerId} - {Score}", highScore.PlayerId, highScore.Score);
        }

        public async Task<IEnumerable<HighScore>> GetTopScoresAsync(int count)
        {
            return await _context.HighScores
                .OrderByDescending(hs => hs.Score)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int?> GetPlayerRankAsync(string playerId)
        {
            var playerBestScore = await _context.HighScores
                .Where(hs => hs.PlayerId == playerId)
                .OrderByDescending(hs => hs.Score)
                .FirstOrDefaultAsync();

            if (playerBestScore == null)
            {
                return null;
            }

            var rank = await _context.HighScores
                .Where(hs => hs.Score > playerBestScore.Score)
                .Select(hs => hs.PlayerId)
                .Distinct()
                .CountAsync();

            return rank + 1;
        }

        public async Task<IEnumerable<HighScore>> GetSectorLeaderboardAsync(int sectorId, int count)
        {
            return await _context.HighScores
                .Where(hs => hs.SectorReached >= sectorId)
                .OrderByDescending(hs => hs.Score)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<HighScore>> GetPlayerHighScoresAsync(string playerId)
        {
            return await _context.HighScores
                .Where(hs => hs.PlayerId == playerId)
                .OrderByDescending(hs => hs.Score)
                .Take(10)
                .ToListAsync();
        }
    }
}

