using FluentValidation;

namespace Social.API.Features.Posts.ShareWithDirectMessage;

public class ShareWithDirectMessageRequestValidator : AbstractValidator<ShareWithDirectMessageRequest>
{
    public ShareWithDirectMessageRequestValidator()
    {
        RuleFor(request => request.To).NotEqual(Guid.Empty);
        RuleFor(request => request.Message).NotEmpty();
    }
}