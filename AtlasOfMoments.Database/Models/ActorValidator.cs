using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class ActorValidator : AbstractValidator<Actor>
{
    public ActorValidator()
    {
        RuleFor(a => a.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(a => a.Email)
            .MaximumLength(200)
            .EmailAddress()
            .When(a => !string.IsNullOrWhiteSpace(a.Email));

        RuleFor(a => a.PhoneNumber)
            .MaximumLength(50)
            .When(a => !string.IsNullOrWhiteSpace(a.PhoneNumber));

        RuleFor(a => a.ProfilePictureUrl)
            .MaximumLength(500)
            .When(a => !string.IsNullOrWhiteSpace(a.ProfilePictureUrl));

        RuleFor(a => a.Notes)
            .MaximumLength(int.MaxValue);
    }
}
