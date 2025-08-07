using FluentValidation;

namespace Social.API.Features.Comments.Likes;

public class LikePostRequestValidator : AbstractValidator<LikeCommentRequest>
{
    public LikePostRequestValidator()
    {
        RuleFor(x => x.CommentId).NotEmpty();
    }
}