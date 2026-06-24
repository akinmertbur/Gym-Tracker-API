namespace GymTracker.API.DTOs.Analytics;

public record VolumeRequest(DateTime From, DateTime To, string GroupBy = "category");
