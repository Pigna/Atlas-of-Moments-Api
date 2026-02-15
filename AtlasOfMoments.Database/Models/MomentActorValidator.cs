using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class MomentActorValidator : AbstractValidator<MomentActor>
{
    public MomentActorValidator()
    {
        RuleFor(ea => ea.MomentId).NotEmpty();
        RuleFor(ea => ea.ActorId).NotEmpty();
    }
}
