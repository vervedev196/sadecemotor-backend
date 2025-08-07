using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.EventPosts;

public sealed class GetEventPostByAccountIdSpecification :BaseSpecification<EventPost>
{
    public GetEventPostByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = eventPost => eventPost.AccountId == accountId || (eventPost.Comments != null && eventPost.Comments.Any(c => c.AccountId == accountId));

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}