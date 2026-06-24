namespace GymTracker.API.DTOs.WorkoutSet;

public record CreateSetRequest(int ExerciseId, int SetNumber, int Reps, decimal Weight);
