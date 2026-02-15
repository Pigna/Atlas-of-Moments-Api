using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentTypeValidator : AbstractValidator<MomentType>
{
    public MomentTypeValidator()
    {
        RuleFor(et => et.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(et => et.Description)
            .MaximumLength(1000);
    }
}
