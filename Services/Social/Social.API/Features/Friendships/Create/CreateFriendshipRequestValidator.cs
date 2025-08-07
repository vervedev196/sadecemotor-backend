using FluentValidation;

namespace Social.API.Features.Friendships.Create;

public class CreateFriendshipRequestValidator : AbstractValidator<CreateFriendshipRequest>
{
    public CreateFriendshipRequestValidator()
    {
        RuleFor(request => request.FromAccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ToAccountId).NotEqual(Guid.Empty);
    }
}