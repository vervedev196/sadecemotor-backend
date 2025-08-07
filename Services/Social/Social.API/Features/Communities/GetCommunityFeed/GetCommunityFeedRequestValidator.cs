using FluentValidation;

namespace Social.API.Features.Communities.GetCommunityFeed;

public class GetCommunityFeedRequestValidator : AbstractValidator<GetCommunityFeedRequest>
{
    public GetCommunityFeedRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
        RuleFor(request => request.PostType).IsInEnum();
    }
}