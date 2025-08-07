using FluentValidation;

namespace Social.API.Features.Communities.KickMember;

public class KickMemberRequestValidator : AbstractValidator<KickMemberRequest>
{
    public KickMemberRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.KickAccountId).NotEqual(Guid.Empty);
    }
}