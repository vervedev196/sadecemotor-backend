using FluentValidation;

namespace Social.API.Features.Communities.Leave;

public class LeaveCommunityRequestValidator : AbstractValidator<LeaveCommunityRequest>
{
    public LeaveCommunityRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}