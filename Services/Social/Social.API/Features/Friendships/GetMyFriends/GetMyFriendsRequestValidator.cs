using FluentValidation;

namespace Social.API.Features.Friendships.GetMyFriends;

public class GetMyFriendsRequestValidator : AbstractValidator<GetMyFriendsRequest>
{
    public GetMyFriendsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}