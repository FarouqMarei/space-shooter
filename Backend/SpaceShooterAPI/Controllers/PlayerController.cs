using Microsoft.AspNetCore.Mvc;
using SpaceShooterAPI.Models;
using SpaceShooterAPI.Services;

namespace SpaceShooterAPI.Controllers
{
    /// <summary>
    /// API controller for player data management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;
        private readonly ILogger<PlayerController> _logger;

        public PlayerController(IPlayerService playerService, ILogger<PlayerController> logger)
        {
            _playerService = playerService;
            _logger = logger;
        }

        /// <summary>
        /// Get player by ID
        /// </summary>
        [HttpGet("{playerId}")]
        public async Task<ActionResult<Player>> GetPlayer(string playerId)
        {
            try
            {
                var player = await _playerService.GetPlayerAsync(playerId);
                
                if (player == null)
                {
                    return NotFound(new { message = "Player not found" });
                }
                
                return Ok(player);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting player {PlayerId}", playerId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Create new player
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Player>> CreatePlayer([FromBody] Player player)
        {
            try
            {
                if (string.IsNullOrEmpty(player.PlayerName))
                {
                    return BadRequest(new { message = "Player name is required" });
                }

                var createdPlayer = await _playerService.CreatePlayerAsync(player);
                return CreatedAtAction(nameof(GetPlayer), new { playerId = createdPlayer.PlayerId }, createdPlayer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating player");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Save player progress
        /// </summary>
        [HttpPost("save")]
        public async Task<ActionResult> SaveProgress([FromBody] Player player)
        {
            try
            {
                if (string.IsNullOrEmpty(player.PlayerId))
                {
                    return BadRequest(new { message = "Player ID is required" });
                }

                await _playerService.UpdatePlayerAsync(player);
                return Ok(new { message = "Progress saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving player progress");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Update player stats
        /// </summary>
        [HttpPut("{playerId}/stats")]
        public async Task<ActionResult> UpdateStats(string playerId, [FromBody] PlayerStatsUpdate stats)
        {
            try
            {
                await _playerService.UpdatePlayerStatsAsync(playerId, stats);
                return Ok(new { message = "Stats updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating player stats");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get player statistics
        /// </summary>
        [HttpGet("{playerId}/statistics")]
        public async Task<ActionResult> GetStatistics(string playerId)
        {
            try
            {
                var stats = await _playerService.GetPlayerStatisticsAsync(playerId);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting player statistics");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Delete player account
        /// </summary>
        [HttpDelete("{playerId}")]
        public async Task<ActionResult> DeletePlayer(string playerId)
        {
            try
            {
                await _playerService.DeletePlayerAsync(playerId);
                return Ok(new { message = "Player deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting player");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class PlayerStatsUpdate
    {
        public int? EnemiesDefeated { get; set; }
        public int? BossesDefeated { get; set; }
        public int? PowerUpsCollected { get; set; }
        public int? Deaths { get; set; }
        public float? PlayTime { get; set; }
    }
}

