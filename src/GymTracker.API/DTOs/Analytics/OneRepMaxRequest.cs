namespace GymTracker.API.DTOs.Analytics;

public record OneRepMaxRequest(int ExerciseId, DateTime From, DateTime To);
