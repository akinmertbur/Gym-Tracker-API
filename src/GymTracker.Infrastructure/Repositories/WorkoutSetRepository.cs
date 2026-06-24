using GymTracker.Domain.Entities;
using GymTracker.Domain.Interfaces;
using GymTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Repositories;

public class WorkoutSetRepository(AppDbContext context) : IWorkoutSetRepository
{
    public async Task<IEnumerable<WorkoutSet>> GetBySessionAsync(int sessionId, int userId) =>
        await context.WorkoutSets
            .Where(s => s.WorkoutSessionId == sessionId && s.WorkoutSession.UserId == userId)
            .Include(s => s.Exercise)
            .OrderBy(s => s.SetNumber)
            .ToListAsync();

    public Task<WorkoutSet?> GetByIdAsync(int id, int userId) =>
        context.WorkoutSets
            .Where(s => s.Id == id && s.WorkoutSession.UserId == userId)
            .Include(s => s.Exercise)
            .FirstOrDefaultAsync();

    public async Task AddAsync(WorkoutSet set) => await context.WorkoutSets.AddAsync(set);

    public void Delete(WorkoutSet set) => context.WorkoutSets.Remove(set);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
