using FluentValidation;

namespace Social.API.Features.Communities.Close;

public class CloseCommunityRequestValidator : AbstractValidator<CloseCommunityRequest>
{
    public CloseCommunityRequestValidator()
    {
        RuleFor(x => x.CommunityId).NotEqual(Guid.Empty);
        RuleFor(x => x.AccountId).NotEqual(Guid.Empty);
    }
}