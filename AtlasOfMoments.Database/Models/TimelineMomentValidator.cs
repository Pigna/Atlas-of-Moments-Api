using FluentValidation;

namespace AtlasOfMoments.Database.Models;

public class TimelineMomentValidator : AbstractValidator<TimelineMoment>
{
    public TimelineMomentValidator()
    {
        RuleFor(tm => tm.TimelineId).NotEmpty();
        RuleFor(tm => tm.MomentId).NotEmpty();
        RuleFor(tm => tm.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}
