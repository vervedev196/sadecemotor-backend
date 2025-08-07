using FluentValidation;

namespace Social.API.Features.Events.CreatePost;

public class CreateEventPostRequestValidator : AbstractValidator<CreateEventPostRequest>
{
    public CreateEventPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.Content).NotEmpty();
    }
}