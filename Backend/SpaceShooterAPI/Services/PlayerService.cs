using Microsoft.EntityFrameworkCore;
using SpaceShooterAPI.Data;
using SpaceShooterAPI.Models;
using SpaceShooterAPI.Controllers;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Service for managing player data
    /// </summary>
    public class PlayerService : IPlayerService
    {
        private readonly GameDbContext _context;
        private readonly ILogger<PlayerService> _logger;

        public PlayerService(GameDbContext context, ILogger<PlayerService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Player?> GetPlayerAsync(string playerId)
        {
            return await _context.Players.FindAsync(playerId);
        }

        public async Task<Player> CreatePlayerAsync(Player player)
        {
            if (string.IsNullOrEmpty(player.PlayerId))
            {
                player.PlayerId = Guid.NewGuid().ToString();
            }

            player.CreatedDate = DateTime.UtcNow;
            player.LastPlayedDate = DateTime.UtcNow;

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created new player: {PlayerId} - {PlayerName}", player.PlayerId, player.PlayerName);

            return player;
        }

        public async Task UpdatePlayerAsync(Player player)
        {
            var existingPlayer = await _context.Players.FindAsync(player.PlayerId);

            if (existingPlayer == null)
            {
                // Create new player if doesn't exist
                await CreatePlayerAsync(player);
                return;
            }

            // Update properties
            existingPlayer.PlayerName = player.PlayerName;
            existingPlayer.CurrentScore = player.CurrentScore;
            existingPlayer.Level = player.Level;
            existingPlayer.CurrentSector = player.CurrentSector;
            existingPlayer.LastPlayedDate = DateTime.UtcNow;
            existingPlayer.TotalPlayTime = player.TotalPlayTime;
            existingPlayer.WeaponLevel = player.WeaponLevel;
            existingPlayer.HealthLevel = player.HealthLevel;
            existingPlayer.ShieldLevel = player.ShieldLevel;
            existingPlayer.SpeedLevel = player.SpeedLevel;

            // Update high score if current score is higher
            if (player.CurrentScore > existingPlayer.HighScore)
            {
                existingPlayer.HighScore = player.CurrentScore;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated player: {PlayerId}", player.PlayerId);
        }

        public async Task UpdatePlayerStatsAsync(string playerId, PlayerStatsUpdate stats)
        {
            var player = await _context.Players.FindAsync(playerId);

            if (player == null)
            {
                throw new Exception("Player not found");
            }

            if (stats.EnemiesDefeated.HasValue)
                player.TotalEnemiesDefeated += stats.EnemiesDefeated.Value;

            if (stats.BossesDefeated.HasValue)
                player.TotalBossesDefeated += stats.BossesDefeated.Value;

            if (stats.PowerUpsCollected.HasValue)
                player.PowerUpsCollected += stats.PowerUpsCollected.Value;

            if (stats.Deaths.HasValue)
                player.TotalDeaths += stats.Deaths.Value;

            if (stats.PlayTime.HasValue)
                player.TotalPlayTime += stats.PlayTime.Value;

            player.LastPlayedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<object> GetPlayerStatisticsAsync(string playerId)
        {
            var player = await _context.Players.FindAsync(playerId);

            if (player == null)
            {
                throw new Exception("Player not found");
            }

            var sessions = await _context.GameSessions
                .Where(s => s.PlayerId == playerId)
                .ToListAsync();

            var achievements = await _context.PlayerAchievements
                .Where(pa => pa.PlayerId == playerId)
                .CountAsync();

            return new
            {
                player.PlayerId,
                player.PlayerName,
                player.HighScore,
                player.Level,
                player.TotalEnemiesDefeated,
                player.TotalBossesDefeated,
                player.TotalDeaths,
                player.PowerUpsCollected,
                player.TotalPlayTime,
                TotalSessions = sessions.Count,
                AchievementsUnlocked = achievements,
                AverageScore = sessions.Any() ? sessions.Average(s => s.FinalScore) : 0,
                BestSectorReached = sessions.Any() ? sessions.Max(s => s.SectorReached) : 0
            };
        }

        public async Task DeletePlayerAsync(string playerId)
        {
            var player = await _context.Players.FindAsync(playerId);

            if (player != null)
            {
                _context.Players.Remove(player);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Deleted player: {PlayerId}", playerId);
            }
        }

        public async Task<IEnumerable<Player>> GetAllPlayersAsync()
        {
            return await _context.Players.ToListAsync();
        }
    }
}

