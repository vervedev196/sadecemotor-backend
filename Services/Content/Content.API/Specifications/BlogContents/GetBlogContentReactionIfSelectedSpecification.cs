using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogContents;

public sealed class GetBlogContentReactionIfSelectedSpecification : BaseSpecification<BlogContentReaction>
{
    public GetBlogContentReactionIfSelectedSpecification(Guid blogContentId , Guid accountId, params string[] includes)
    {
        Criteria = content => content.BlogContentId == blogContentId && content.AccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}