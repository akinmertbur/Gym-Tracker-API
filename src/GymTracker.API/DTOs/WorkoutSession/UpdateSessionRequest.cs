namespace GymTracker.API.DTOs.WorkoutSession;

public record UpdateSessionRequest(string Name, DateTime Date, string? Notes);
