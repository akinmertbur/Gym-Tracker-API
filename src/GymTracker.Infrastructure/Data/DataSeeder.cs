using GymTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymTracker.Infrastructure.Data;

public class DataSeeder(AppDbContext context, ILogger<DataSeeder> logger)
{
    public async Task SeedAsync()
    {
        if (await context.Categories.AnyAsync())
            return;

        logger.LogInformation("Seeding categories and exercises...");

        var categories = new List<Category>
        {
            new() { Name = "Chest", Exercises = [
                new Exercise { Name = "Bench Press" },
                new Exercise { Name = "Incline Dumbbell Press" },
                new Exercise { Name = "Cable Fly" },
                new Exercise { Name = "Push-Up" }
            ]},
            new() { Name = "Back", Exercises = [
                new Exercise { Name = "Deadlift" },
                new Exercise { Name = "Pull-Up" },
                new Exercise { Name = "Barbell Row" },
                new Exercise { Name = "Lat Pulldown" },
                new Exercise { Name = "Seated Cable Row" }
            ]},
            new() { Name = "Legs", Exercises = [
                new Exercise { Name = "Squat" },
                new Exercise { Name = "Leg Press" },
                new Exercise { Name = "Romanian Deadlift" },
                new Exercise { Name = "Leg Curl" },
                new Exercise { Name = "Leg Extension" },
                new Exercise { Name = "Calf Raise" }
            ]},
            new() { Name = "Shoulders", Exercises = [
                new Exercise { Name = "Overhead Press" },
                new Exercise { Name = "Lateral Raise" },
                new Exercise { Name = "Front Raise" },
                new Exercise { Name = "Face Pull" }
            ]},
            new() { Name = "Biceps", Exercises = [
                new Exercise { Name = "Barbell Curl" },
                new Exercise { Name = "Hammer Curl" },
                new Exercise { Name = "Preacher Curl" }
            ]},
            new() { Name = "Triceps", Exercises = [
                new Exercise { Name = "Tricep Pushdown" },
                new Exercise { Name = "Skull Crusher" },
                new Exercise { Name = "Overhead Tricep Extension" }
            ]},
            new() { Name = "Core", Exercises = [
                new Exercise { Name = "Plank" },
                new Exercise { Name = "Cable Crunch" },
                new Exercise { Name = "Hanging Leg Raise" }
            ]},
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeding complete: {CategoryCount} categories, {ExerciseCount} exercises.",
            categories.Count, categories.Sum(c => c.Exercises.Count));
    }
}
