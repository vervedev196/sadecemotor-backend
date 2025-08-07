using FluentValidation;

namespace Social.API.Features.Communities.Accept;

public class AcceptJoinCommunityRequestValidator : AbstractValidator<AcceptJoinCommunityRequest>
{
    public AcceptJoinCommunityRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}