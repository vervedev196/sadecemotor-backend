using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Friendships;

public sealed class GetPendingFriendshipSpecification : BaseSpecification<Friendship>
{
    public GetPendingFriendshipSpecification(Guid accountId, params string[] includes)
    {
        Criteria = friendship => friendship.ToAccountId == accountId && friendship.Status == FriendshipStatus.Pending;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}