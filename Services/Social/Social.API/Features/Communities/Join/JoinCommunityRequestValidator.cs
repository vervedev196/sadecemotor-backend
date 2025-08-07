using FluentValidation;

namespace Social.API.Features.Communities.Join;

public class JoinCommunityRequestValidator : AbstractValidator<JoinCommunityRequest>
{
    public JoinCommunityRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}