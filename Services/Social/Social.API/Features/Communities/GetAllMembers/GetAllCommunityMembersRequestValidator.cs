using FluentValidation;

namespace Social.API.Features.Communities.GetAllMembers;

public class GetAllCommunityMembersRequestValidator : AbstractValidator<GetAllCommunityMembersRequest>
{
    public GetAllCommunityMembersRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1);
    }
}