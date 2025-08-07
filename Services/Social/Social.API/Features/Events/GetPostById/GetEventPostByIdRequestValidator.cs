using FluentValidation;

namespace Social.API.Features.Events.GetPostById;

public class GetEventPostByIdRequestValidator : AbstractValidator<GetEventPostByIdRequest>
{
    public GetEventPostByIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.EventPostId).NotEqual(Guid.Empty);
    }
}