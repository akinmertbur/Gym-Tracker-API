using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Interfaces;

public interface IWorkoutSessionRepository
{
    Task<IEnumerable<WorkoutSession>> GetAllByUserAsync(int userId);
    Task<WorkoutSession?> GetByIdAndUserAsync(int id, int userId);
    Task AddAsync(WorkoutSession session);
    void Update(WorkoutSession session);
    void Delete(WorkoutSession session);
    Task SaveChangesAsync();
}
