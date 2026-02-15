using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MapComponentValidator : AbstractValidator<MapComponent>
{
    public MapComponentValidator()
    {
        RuleFor(mc => mc.UserId)
            .NotEmpty();

        RuleFor(mc => mc.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(mc => mc.MapType)
            .MaximumLength(100);

        RuleFor(mc => mc.NestingLevel)
            .InclusiveBetween(0, 10);

        RuleFor(mc => mc.MapImageUrl)
            .MaximumLength(500)
            .When(mc => !string.IsNullOrWhiteSpace(mc.MapImageUrl));
    }
}
