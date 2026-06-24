using GymTracker.API.DTOs.Analytics;
using GymTracker.API.Extensions;
using GymTracker.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalyticsController(IAnalyticsRepository analyticsRepo) : ControllerBase
{
    /// <summary>
    /// Returns total volume (reps * weight) grouped by muscle category or session.
    /// GroupBy: "category" | "session"
    /// </summary>
    [HttpGet("volume")]
    public async Task<IActionResult> Volume(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] string groupBy = "category")
    {
        var userId = User.GetUserId();

        if (groupBy.Equals("session", StringComparison.OrdinalIgnoreCase))
        {
            var data = await analyticsRepo.GetVolumeBySessionAsync(userId, from, to);
            return Ok(data);
        }
        else
        {
            var data = await analyticsRepo.GetVolumeByCategoryAsync(userId, from, to);
            return Ok(data);
        }
    }

    /// <summary>
    /// Returns estimated 1RM trend using Epley formula: Weight * (1 + Reps / 30).
    /// One data point per session where the exercise was performed.
    /// </summary>
    [HttpGet("1rm")]
    public async Task<IActionResult> OneRepMax(
        [FromQuery] int exerciseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        if (exerciseId <= 0)
            return BadRequest(new { message = "A valid exerciseId is required." });

        var data = await analyticsRepo.GetOneRepMaxTrendAsync(User.GetUserId(), exerciseId, from, to);
        return Ok(data);
    }
}
