using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(u => u.Username)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(u => u.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(u => u.OAuthProvider)
            .MaximumLength(50);

        RuleFor(u => u.OAuthProviderId)
            .MaximumLength(100);

        RuleFor(u => u.ProfilePictureUrl)
            .MaximumLength(500)
            .When(u => !string.IsNullOrWhiteSpace(u.ProfilePictureUrl));
    }
}
