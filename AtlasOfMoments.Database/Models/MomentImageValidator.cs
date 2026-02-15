using System;
using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentImageValidator : AbstractValidator<MomentImage>
{
    public MomentImageValidator()
    {
        RuleFor(ei => ei.MomentId).NotEmpty();

        RuleFor(ei => ei.ImageUrl)
            .NotEmpty()
            .MaximumLength(500)
            .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
            .WithMessage("ImageUrl must be a valid absolute URL");

        RuleFor(ei => ei.Caption)
            .MaximumLength(4000);

        RuleFor(ei => ei.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}
