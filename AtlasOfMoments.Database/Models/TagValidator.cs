using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class TagValidator : AbstractValidator<Tag>
{
    public TagValidator()
    {
        RuleFor(t => t.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(t => t.Category)
            .MaximumLength(100);
    }
}
