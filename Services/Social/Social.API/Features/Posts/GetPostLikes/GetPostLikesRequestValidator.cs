using FluentValidation;

namespace Social.API.Features.Posts.GetPostLikes;

public class GetPostLikesRequestValidator : AbstractValidator<GetPostLikesRequest>
{
    public GetPostLikesRequestValidator()
    {
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}