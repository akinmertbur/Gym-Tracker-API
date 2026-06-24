namespace GymTracker.Domain.Entities;

public class WorkoutSession
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Notes { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<WorkoutSet> WorkoutSets { get; set; } = [];
}
