using FluentValidation;

namespace Social.API.Features.Posts.Delete;

public class DeletePostRequestValidator : AbstractValidator<DeletePostRequest>
{
    public DeletePostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
    }
}