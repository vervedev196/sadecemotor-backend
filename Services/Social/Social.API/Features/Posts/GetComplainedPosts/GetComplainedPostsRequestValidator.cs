using FluentValidation;

namespace Social.API.Features.Posts.GetComplainedPosts;

public class GetComplainedPostsRequestValidator : AbstractValidator<GetComplainedPostsRequest>
{
    public GetComplainedPostsRequestValidator()
    {
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}