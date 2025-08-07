using FluentValidation;

namespace Social.API.Features.Friendships.PendingRequests;

public class GetPendingFriendshipRequestValidator : AbstractValidator<GetPendingFriendshipRequest>
{
    public GetPendingFriendshipRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}