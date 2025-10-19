using Microsoft.AspNetCore.Mvc;
using SpaceShooterAPI.Models;
using SpaceShooterAPI.Services;

namespace SpaceShooterAPI.Controllers
{
    /// <summary>
    /// API controller for achievement management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AchievementController : ControllerBase
    {
        private readonly IAchievementService _achievementService;
        private readonly ILogger<AchievementController> _logger;

        public AchievementController(IAchievementService achievementService, ILogger<AchievementController> logger)
        {
            _achievementService = achievementService;
            _logger = logger;
        }

        /// <summary>
        /// Get all available achievements
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Achievement>>> GetAllAchievements()
        {
            try
            {
                var achievements = await _achievementService.GetAllAchievementsAsync();
                return Ok(achievements);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting achievements");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get player's unlocked achievements
        /// </summary>
        [HttpGet("player/{playerId}")]
        public async Task<ActionResult<IEnumerable<Achievement>>> GetPlayerAchievements(string playerId)
        {
            try
            {
                var achievements = await _achievementService.GetPlayerAchievementsAsync(playerId);
                return Ok(achievements);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting player achievements");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Unlock an achievement for a player
        /// </summary>
        [HttpPost("unlock")]
        public async Task<ActionResult> UnlockAchievement([FromBody] UnlockRequest request)
        {
            try
            {
                await _achievementService.UnlockAchievementAsync(request.PlayerId, request.AchievementId);
                return Ok(new { message = "Achievement unlocked successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unlocking achievement");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Check if player has an achievement
        /// </summary>
        [HttpGet("has/{playerId}/{achievementId}")]
        public async Task<ActionResult> HasAchievement(string playerId, int achievementId)
        {
            try
            {
                var hasAchievement = await _achievementService.HasAchievementAsync(playerId, achievementId);
                return Ok(new { playerId, achievementId, hasAchievement });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking achievement");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class UnlockRequest
    {
        public string PlayerId { get; set; }
        public int AchievementId { get; set; }
    }
}

