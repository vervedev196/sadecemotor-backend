using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Friendships;

public sealed class GetFriendshipSpecification : BaseSpecification<Friendship>
{
    public GetFriendshipSpecification(Guid fromAccountId, Guid toAccountId, params string[] includes)
    {
        Criteria = friendship => (friendship.FromAccountId == fromAccountId && friendship.ToAccountId == toAccountId) ||
                                 (friendship.FromAccountId == toAccountId && friendship.ToAccountId == fromAccountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}