using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentValidator : AbstractValidator<Moment>
{
    public MomentValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(e => e.DateTime)
            .NotEmpty();

        RuleFor(e => e.LocationName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(e => e.Description)
            .MaximumLength(4000);

        RuleFor(e => e.PersonalHighlights)
            .MaximumLength(4000);

        RuleFor(e => e.Latitude)
            .InclusiveBetween(-90, 90)
            .When(e => e.Latitude.HasValue);

        RuleFor(e => e.Longitude)
            .InclusiveBetween(-180, 180)
            .When(e => e.Longitude.HasValue);

        RuleFor(e => e.CreatedByUserId)
            .NotEmpty();
    }
}
