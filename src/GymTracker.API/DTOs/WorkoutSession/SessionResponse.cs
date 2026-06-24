using GymTracker.API.DTOs.WorkoutSet;

namespace GymTracker.API.DTOs.WorkoutSession;

public record SessionResponse(
    int Id,
    string Name,
    DateTime Date,
    string? Notes,
    IEnumerable<SetResponse> Sets);
