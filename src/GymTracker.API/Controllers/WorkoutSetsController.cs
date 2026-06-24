using GymTracker.API.DTOs.WorkoutSet;
using GymTracker.API.Extensions;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.API.Controllers;

[ApiController]
[Route("api/sessions/{sessionId:int}/sets")]
[Authorize]
public class WorkoutSetsController(
    IWorkoutSessionRepository sessionRepo,
    IWorkoutSetRepository setRepo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SetResponse>>> GetAll(int sessionId)
    {
        if (!await SessionBelongsToUserAsync(sessionId))
            return NotFound();

        var sets = await setRepo.GetBySessionAsync(sessionId, User.GetUserId());
        return Ok(sets.Select(MapToResponse));
    }

    [HttpPost]
    public async Task<ActionResult<SetResponse>> Create(int sessionId, CreateSetRequest request)
    {
        if (!await SessionBelongsToUserAsync(sessionId))
            return NotFound();

        var set = new WorkoutSet
        {
            WorkoutSessionId = sessionId,
            ExerciseId = request.ExerciseId,
            SetNumber = request.SetNumber,
            Reps = request.Reps,
            Weight = request.Weight
        };

        await setRepo.AddAsync(set);
        await setRepo.SaveChangesAsync();

        var saved = await setRepo.GetByIdAsync(set.Id, User.GetUserId());
        return CreatedAtAction(nameof(GetAll), new { sessionId }, MapToResponse(saved!));
    }

    [HttpDelete("{setId:int}")]
    public async Task<IActionResult> Delete(int sessionId, int setId)
    {
        if (!await SessionBelongsToUserAsync(sessionId))
            return NotFound();

        var set = await setRepo.GetByIdAsync(setId, User.GetUserId());
        if (set is null || set.WorkoutSessionId != sessionId)
            return NotFound();

        setRepo.Delete(set);
        await setRepo.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> SessionBelongsToUserAsync(int sessionId)
    {
        var session = await sessionRepo.GetByIdAndUserAsync(sessionId, User.GetUserId());
        return session is not null;
    }

    private static SetResponse MapToResponse(WorkoutSet s) => new(
        s.Id,
        s.ExerciseId,
        s.Exercise?.Name ?? string.Empty,
        s.Exercise?.Category?.Name ?? string.Empty,
        s.SetNumber,
        s.Reps,
        s.Weight);
}
