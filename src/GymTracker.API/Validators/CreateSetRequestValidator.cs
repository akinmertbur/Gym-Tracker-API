using FluentValidation;
using GymTracker.API.DTOs.WorkoutSet;

namespace GymTracker.API.Validators;

public class CreateSetRequestValidator : AbstractValidator<CreateSetRequest>
{
    public CreateSetRequestValidator()
    {
        RuleFor(x => x.ExerciseId).GreaterThan(0).WithMessage("A valid ExerciseId is required.");
        RuleFor(x => x.SetNumber).GreaterThan(0).WithMessage("SetNumber must be greater than 0.");
        RuleFor(x => x.Reps).GreaterThan(0).WithMessage("Reps must be greater than 0.");
        RuleFor(x => x.Weight).GreaterThan(0).WithMessage("Weight must be greater than 0.");
    }
}
