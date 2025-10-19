using Microsoft.AspNetCore.Mvc;
using SpaceShooterAPI.Models;
using SpaceShooterAPI.Services;

namespace SpaceShooterAPI.Controllers
{
    /// <summary>
    /// API controller for leaderboard functionality
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService _leaderboardService;
        private readonly ILogger<LeaderboardController> _logger;

        public LeaderboardController(ILeaderboardService leaderboardService, ILogger<LeaderboardController> logger)
        {
            _leaderboardService = leaderboardService;
            _logger = logger;
        }

        /// <summary>
        /// Submit a high score
        /// </summary>
        [HttpPost("submit")]
        public async Task<ActionResult> SubmitHighScore([FromBody] HighScore highScore)
        {
            try
            {
                if (string.IsNullOrEmpty(highScore.PlayerId))
                {
                    return BadRequest(new { message = "Player ID is required" });
                }

                if (highScore.Score <= 0)
                {
                    return BadRequest(new { message = "Score must be greater than 0" });
                }

                await _leaderboardService.SubmitHighScoreAsync(highScore);
                return Ok(new { message = "High score submitted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting high score");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get top N high scores
        /// </summary>
        [HttpGet("top/{count}")]
        public async Task<ActionResult<IEnumerable<HighScore>>> GetTopScores(int count = 10)
        {
            try
            {
                if (count <= 0 || count > 100)
                {
                    return BadRequest(new { message = "Count must be between 1 and 100" });
                }

                var topScores = await _leaderboardService.GetTopScoresAsync(count);
                return Ok(topScores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top scores");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get player's rank
        /// </summary>
        [HttpGet("rank/{playerId}")]
        public async Task<ActionResult> GetPlayerRank(string playerId)
        {
            try
            {
                var rank = await _leaderboardService.GetPlayerRankAsync(playerId);
                
                if (rank == null)
                {
                    return NotFound(new { message = "Player not found on leaderboard" });
                }
                
                return Ok(new { playerId, rank = rank.Value });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting player rank");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get leaderboard for specific sector
        /// </summary>
        [HttpGet("sector/{sectorId}")]
        public async Task<ActionResult<IEnumerable<HighScore>>> GetSectorLeaderboard(int sectorId, [FromQuery] int count = 10)
        {
            try
            {
                var scores = await _leaderboardService.GetSectorLeaderboardAsync(sectorId, count);
                return Ok(scores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sector leaderboard");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get player's high score history
        /// </summary>
        [HttpGet("player/{playerId}/history")]
        public async Task<ActionResult<IEnumerable<HighScore>>> GetPlayerHistory(string playerId)
        {
            try
            {
                var history = await _leaderboardService.GetPlayerHighScoresAsync(playerId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting player history");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }
}

