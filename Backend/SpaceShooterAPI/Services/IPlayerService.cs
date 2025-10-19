using SpaceShooterAPI.Models;
using SpaceShooterAPI.Controllers;

namespace SpaceShooterAPI.Services
{
    /// <summary>
    /// Interface for player data service
    /// </summary>
    public interface IPlayerService
    {
        Task<Player?> GetPlayerAsync(string playerId);
        Task<Player> CreatePlayerAsync(Player player);
        Task UpdatePlayerAsync(Player player);
        Task UpdatePlayerStatsAsync(string playerId, PlayerStatsUpdate stats);
        Task<object> GetPlayerStatisticsAsync(string playerId);
        Task DeletePlayerAsync(string playerId);
        Task<IEnumerable<Player>> GetAllPlayersAsync();
    }
}

