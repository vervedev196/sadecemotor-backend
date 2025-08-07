using FluentValidation;

namespace Social.API.Features.Communities.PendingJoinRequests;

public class PendingJoinRequestValidator : AbstractValidator<PendingJoinRequest>
{
    public PendingJoinRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}