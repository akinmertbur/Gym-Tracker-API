namespace GymTracker.API.DTOs.WorkoutSession;

public record CreateSessionRequest(string Name, DateTime Date, string? Notes);
