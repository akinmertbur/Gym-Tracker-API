namespace GymTracker.Domain.Interfaces;

public record VolumeByCategory(string Category, decimal TotalVolume);
public record VolumeBySession(int SessionId, string SessionName, DateTime Date, decimal TotalVolume);
public record OneRepMaxPoint(DateTime Date, int SessionId, string SessionName, decimal MaxOneRepMax);

public interface IAnalyticsRepository
{
    Task<IEnumerable<VolumeByCategory>> GetVolumeByCategoryAsync(int userId, DateTime from, DateTime to);
    Task<IEnumerable<VolumeBySession>> GetVolumeBySessionAsync(int userId, DateTime from, DateTime to);
    Task<IEnumerable<OneRepMaxPoint>> GetOneRepMaxTrendAsync(int userId, int exerciseId, DateTime from, DateTime to);
}
