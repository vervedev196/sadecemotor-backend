using FluentValidation;

namespace Social.API.Features.Friendships.Accept;

public class AcceptFriendshipRequestValidator : AbstractValidator<AcceptFriendshipRequest>
{
    public AcceptFriendshipRequestValidator()
    {
        RuleFor(request => request.FromAccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ToAccountId).NotEqual(Guid.Empty);
    }
}