using FluentValidation;

namespace Social.API.Features.Communities.Reject;

public class RejectJoinCommunityRequestValidator : AbstractValidator<RejectJoinCommunityRequest>
{
    public RejectJoinCommunityRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.RejectAccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}