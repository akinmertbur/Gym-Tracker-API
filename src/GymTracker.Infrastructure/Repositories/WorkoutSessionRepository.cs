using GymTracker.Domain.Entities;
using GymTracker.Domain.Interfaces;
using GymTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Repositories;

public class WorkoutSessionRepository(AppDbContext context) : IWorkoutSessionRepository
{
    public async Task<IEnumerable<WorkoutSession>> GetAllByUserAsync(int userId) =>
        await context.WorkoutSessions
            .Where(s => s.UserId == userId)
            .Include(s => s.WorkoutSets)
                .ThenInclude(ws => ws.Exercise)
                    .ThenInclude(e => e.Category)
            .OrderByDescending(s => s.Date)
            .ToListAsync();

    public Task<WorkoutSession?> GetByIdAndUserAsync(int id, int userId) =>
        context.WorkoutSessions
            .Where(s => s.Id == id && s.UserId == userId)
            .Include(s => s.WorkoutSets)
                .ThenInclude(ws => ws.Exercise)
                    .ThenInclude(e => e.Category)
            .FirstOrDefaultAsync();

    public async Task AddAsync(WorkoutSession session) =>
        await context.WorkoutSessions.AddAsync(session);

    public void Update(WorkoutSession session) =>
        context.WorkoutSessions.Update(session);

    public void Delete(WorkoutSession session) =>
        context.WorkoutSessions.Remove(session);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
