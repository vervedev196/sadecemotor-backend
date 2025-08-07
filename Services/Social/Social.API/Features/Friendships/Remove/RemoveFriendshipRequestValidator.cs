using FluentValidation;

namespace Social.API.Features.Friendships.Remove;

public class RemoveFriendshipRequestValidator : AbstractValidator<RemoveFriendshipRequest>
{
    public RemoveFriendshipRequestValidator()
    {
        RuleFor(request => request.FromAccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ToAccountId).NotEqual(Guid.Empty);
    }
}