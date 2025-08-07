using FluentValidation;

namespace Social.API.Features.Communities.MemberSearch;

public class CommunityMemberSearchRequestValidator : AbstractValidator<CommunityMemberSearchRequest>
{
    public CommunityMemberSearchRequestValidator()
    {
        RuleFor(request => request.Keyword).NotEmpty();
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}