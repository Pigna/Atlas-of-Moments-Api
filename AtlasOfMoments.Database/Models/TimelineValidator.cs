using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class TimelineValidator : AbstractValidator<Timeline>
{
    public TimelineValidator()
    {
        RuleFor(t => t.UserId)
            .NotEmpty();

        RuleFor(t => t.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(t => t.Description)
            .MaximumLength(4000);
    }
}
