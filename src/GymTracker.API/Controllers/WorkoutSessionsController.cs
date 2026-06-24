using GymTracker.API.DTOs.WorkoutSession;
using GymTracker.API.DTOs.WorkoutSet;
using GymTracker.API.Extensions;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutSessionsController(IWorkoutSessionRepository sessionRepo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessionResponse>>> GetAll()
    {
        var sessions = await sessionRepo.GetAllByUserAsync(User.GetUserId());
        return Ok(sessions.Select(MapToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SessionResponse>> GetById(int id)
    {
        var session = await sessionRepo.GetByIdAndUserAsync(id, User.GetUserId());
        if (session is null) return NotFound();
        return Ok(MapToResponse(session));
    }

    [HttpPost]
    public async Task<ActionResult<SessionResponse>> Create(CreateSessionRequest request)
    {
        var session = new WorkoutSession
        {
            UserId = User.GetUserId(),
            Name = request.Name,
            Date = request.Date.ToUniversalTime(),
            Notes = request.Notes
        };

        await sessionRepo.AddAsync(session);
        await sessionRepo.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = session.Id }, MapToResponse(session));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateSessionRequest request)
    {
        var session = await sessionRepo.GetByIdAndUserAsync(id, User.GetUserId());
        if (session is null) return NotFound();

        session.Name = request.Name;
        session.Date = request.Date.ToUniversalTime();
        session.Notes = request.Notes;

        sessionRepo.Update(session);
        await sessionRepo.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var session = await sessionRepo.GetByIdAndUserAsync(id, User.GetUserId());
        if (session is null) return NotFound();

        sessionRepo.Delete(session);
        await sessionRepo.SaveChangesAsync();

        return NoContent();
    }

    private static SessionResponse MapToResponse(WorkoutSession s) => new(
        s.Id,
        s.Name,
        s.Date,
        s.Notes,
        s.WorkoutSets.Select(ws => new SetResponse(
            ws.Id,
            ws.ExerciseId,
            ws.Exercise?.Name ?? string.Empty,
            ws.Exercise?.Category?.Name ?? string.Empty,
            ws.SetNumber,
            ws.Reps,
            ws.Weight)));
}
