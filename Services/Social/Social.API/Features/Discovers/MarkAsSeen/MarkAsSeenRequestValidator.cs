using FluentValidation;

namespace Social.API.Features.Discovers.MarkAsSeen;

public class MarkAsSeenRequestValidator : AbstractValidator<MarkAsSeenRequest>
{
    public MarkAsSeenRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}