using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Friendships;

public sealed class GetFriendshipByStatusSpecification : BaseSpecification<Friendship>
{
    public GetFriendshipByStatusSpecification(Guid fromAccountId, Guid toAccountId, FriendshipStatus status, params string[] includes)
    {
        Criteria = friendship => (
                                     (friendship.FromAccountId == fromAccountId && friendship.ToAccountId == toAccountId) ||
                                     (friendship.FromAccountId == toAccountId && friendship.ToAccountId == fromAccountId)
                                 )
                                 && friendship.Status == status;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}