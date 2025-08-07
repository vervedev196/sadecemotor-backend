using FluentValidation;

namespace Social.API.Features.Posts.HasNewPosts;

public class HasNewPostsRequestValidator : AbstractValidator<HasNewPostsRequest>
{
    public HasNewPostsRequestValidator()
    {
        RuleFor(request => request.From).NotNull();
    }
}