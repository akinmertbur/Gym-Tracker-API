using GymTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.HasIndex(c => c.Name).IsUnique();
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Exercise>(e =>
        {
            e.Property(ex => ex.Name).HasMaxLength(150).IsRequired();
            e.HasOne(ex => ex.Category)
             .WithMany(c => c.Exercises)
             .HasForeignKey(ex => ex.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WorkoutSession>(e =>
        {
            e.Property(ws => ws.Name).HasMaxLength(200).IsRequired();
            e.Property(ws => ws.Notes).HasMaxLength(1000);
            e.HasOne(ws => ws.User)
             .WithMany(u => u.WorkoutSessions)
             .HasForeignKey(ws => ws.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutSet>(e =>
        {
            e.Property(s => s.Weight).HasPrecision(7, 2);
            e.HasOne(s => s.WorkoutSession)
             .WithMany(ws => ws.WorkoutSets)
             .HasForeignKey(s => s.WorkoutSessionId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Exercise)
             .WithMany(ex => ex.WorkoutSets)
             .HasForeignKey(s => s.ExerciseId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
