using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogContents;

public class GetBlogContentByUrlSpecification : BaseSpecification<BlogContent>
{
    public GetBlogContentByUrlSpecification(string slug, params string[] includes)
    {
        Criteria = bg => bg.Slug == slug;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}