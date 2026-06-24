using FluentValidation;
using GymTracker.API.DTOs.WorkoutSession;

namespace GymTracker.API.Validators;

public class CreateSessionRequestValidator : AbstractValidator<CreateSessionRequest>
{
    public CreateSessionRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Session name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Session date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Session date cannot be in the future.");
    }
}
