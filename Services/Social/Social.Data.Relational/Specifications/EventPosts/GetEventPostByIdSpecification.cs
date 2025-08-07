using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.EventPosts;

public sealed class GetEventPostByIdSpecification :BaseSpecification<EventPost>
{
    public GetEventPostByIdSpecification(Guid eventPostId, params string[] includes)
    {
        Criteria = eventPost => eventPost.EventPostId == eventPostId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}