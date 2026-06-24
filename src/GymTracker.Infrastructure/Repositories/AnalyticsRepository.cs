using GymTracker.Domain.Interfaces;
using GymTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Repositories;

public class AnalyticsRepository(AppDbContext context) : IAnalyticsRepository
{
    public async Task<IEnumerable<VolumeByCategory>> GetVolumeByCategoryAsync(
        int userId, DateTime from, DateTime to)
    {
        var sets = await context.WorkoutSets
            .Where(s => s.WorkoutSession.UserId == userId
                     && s.WorkoutSession.Date >= from
                     && s.WorkoutSession.Date <= to)
            .Select(s => new
            {
                CategoryName = s.Exercise.Category.Name,
                s.Reps,
                s.Weight
            })
            .ToListAsync();

        return sets
            .GroupBy(s => s.CategoryName)
            .Select(g => new VolumeByCategory(g.Key, g.Sum(s => s.Reps * s.Weight)))
            .OrderByDescending(x => x.TotalVolume);
    }

    public async Task<IEnumerable<VolumeBySession>> GetVolumeBySessionAsync(
        int userId, DateTime from, DateTime to)
    {
        var sets = await context.WorkoutSets
            .Where(s => s.WorkoutSession.UserId == userId
                     && s.WorkoutSession.Date >= from
                     && s.WorkoutSession.Date <= to)
            .Select(s => new
            {
                s.WorkoutSessionId,
                SessionName = s.WorkoutSession.Name,
                SessionDate = s.WorkoutSession.Date,
                s.Reps,
                s.Weight
            })
            .ToListAsync();

        return sets
            .GroupBy(s => new { s.WorkoutSessionId, s.SessionName, s.SessionDate })
            .Select(g => new VolumeBySession(
                g.Key.WorkoutSessionId,
                g.Key.SessionName,
                g.Key.SessionDate,
                g.Sum(s => s.Reps * s.Weight)))
            .OrderBy(x => x.Date);
    }

    public async Task<IEnumerable<OneRepMaxPoint>> GetOneRepMaxTrendAsync(
        int userId, int exerciseId, DateTime from, DateTime to)
    {
        // Epley formula: 1RM = Weight * (1 + Reps / 30) — applied client-side
        var sets = await context.WorkoutSets
            .Where(s => s.WorkoutSession.UserId == userId
                     && s.ExerciseId == exerciseId
                     && s.WorkoutSession.Date >= from
                     && s.WorkoutSession.Date <= to)
            .Select(s => new
            {
                s.WorkoutSessionId,
                SessionName = s.WorkoutSession.Name,
                SessionDate = s.WorkoutSession.Date,
                s.Reps,
                s.Weight
            })
            .ToListAsync();

        return sets
            .GroupBy(s => new { s.WorkoutSessionId, s.SessionName, s.SessionDate })
            .Select(g => new OneRepMaxPoint(
                g.Key.SessionDate,
                g.Key.WorkoutSessionId,
                g.Key.SessionName,
                g.Max(s => s.Weight * (1 + (decimal)s.Reps / 30m))))
            .OrderBy(x => x.Date);
    }
}
