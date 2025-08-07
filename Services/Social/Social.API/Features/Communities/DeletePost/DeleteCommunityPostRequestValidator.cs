using FluentValidation;

namespace Social.API.Features.Communities.DeletePost;

public class DeleteCommunityPostRequestValidator : AbstractValidator<DeleteCommunityPostRequest>
{
    public DeleteCommunityPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
    }
}