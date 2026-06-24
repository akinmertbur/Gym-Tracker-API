namespace GymTracker.API.DTOs.WorkoutSet;

public record SetResponse(
    int Id,
    int ExerciseId,
    string ExerciseName,
    string CategoryName,
    int SetNumber,
    int Reps,
    decimal Weight);
