using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.Friendships;

public sealed class GetMyFriendshipSpecification : BaseSpecification<Friendship>
{
    public GetMyFriendshipSpecification(Guid accountId, params string[] includes)
    {
        Criteria = friendship => (friendship.FromAccountId == accountId || friendship.ToAccountId == accountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetMyFriendshipSpecification(Guid accountId, FriendshipStatus status, params string[] includes)
    {
        Criteria = friendship => (friendship.FromAccountId == accountId || friendship.ToAccountId == accountId) && 
                                 friendship.Status == status;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}