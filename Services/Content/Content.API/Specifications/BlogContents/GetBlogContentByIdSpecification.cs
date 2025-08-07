using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogContents;

public sealed class GetBlogContentByIdSpecification: BaseSpecification<BlogContent>
{
    public GetBlogContentByIdSpecification(Guid? blogContentId, string? contentSlug, params string[] includes)
    {
        if (blogContentId != null)
        {
            Criteria = content => content.BlogContentId == blogContentId;
        }
        else if (contentSlug != null)
        {
            Criteria = content => content.Slug == contentSlug;
        }
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}