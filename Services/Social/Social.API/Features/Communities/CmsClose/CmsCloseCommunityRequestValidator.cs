using FluentValidation;

namespace Social.API.Features.Communities.CmsClose;

public class CmsCloseCommunityRequestValidator : AbstractValidator<CmsCloseCommunityRequest>
{
    public CmsCloseCommunityRequestValidator()
    {
        RuleFor(x => x.CommunityId).NotEqual(Guid.Empty);
    }
}