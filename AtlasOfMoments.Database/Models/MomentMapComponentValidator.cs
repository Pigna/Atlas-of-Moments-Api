using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentMapComponentValidator : AbstractValidator<MomentMapComponent>
{
    public MomentMapComponentValidator()
    {
        RuleFor(emc => emc.EventId).NotEmpty();
        RuleFor(emc => emc.MapComponentId).NotEmpty();
    }
}
