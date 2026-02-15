using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class TimelineMapComponentValidator : AbstractValidator<TimelineMapComponent>
{
    public TimelineMapComponentValidator()
    {
        RuleFor(tmc => tmc.TimelineId).NotEmpty();
        RuleFor(tmc => tmc.MapComponentId).NotEmpty();
    }
}
