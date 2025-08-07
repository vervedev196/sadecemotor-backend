using FluentValidation;

namespace Social.API.Features.Events.CreateComment;

public class CreateEventPostCommentRequestValidator : AbstractValidator<CreateEventPostCommentRequest>
{
    public CreateEventPostCommentRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
        RuleFor(request => request.Message).NotEmpty();
    }
}