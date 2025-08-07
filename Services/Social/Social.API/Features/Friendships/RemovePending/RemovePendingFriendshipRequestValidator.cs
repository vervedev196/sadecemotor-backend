using FluentValidation;

namespace Social.API.Features.Friendships.RemovePending;

public class RemovePendingFriendshipRequestValidator : AbstractValidator<RemovePendingFriendshipRequest>
{
    public RemovePendingFriendshipRequestValidator()
    {
        RuleFor(request => request.FromAccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ToAccountId).NotEqual(Guid.Empty);
    }
}