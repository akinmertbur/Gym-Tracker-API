using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Interfaces;

public interface IWorkoutSetRepository
{
    Task<IEnumerable<WorkoutSet>> GetBySessionAsync(int sessionId, int userId);
    Task<WorkoutSet?> GetByIdAsync(int id, int userId);
    Task AddAsync(WorkoutSet set);
    void Delete(WorkoutSet set);
    Task SaveChangesAsync();
}
