using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentMapComponentValidator : AbstractValidator<MomentMapComponent>
{
    public MomentMapComponentValidator()
    {
        RuleFor(emc => emc.MomentId).NotEmpty();
        RuleFor(emc => emc.MapComponentId).NotEmpty();
    }
}
