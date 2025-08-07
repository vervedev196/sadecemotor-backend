using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogCategories;

public sealed class GetBlogCategoryByIdSpecification: BaseSpecification<BlogCategory>
{
    public GetBlogCategoryByIdSpecification(Guid blogCategoryId, params string[] includes)
    {
        Criteria = category => category.BlogCategoryId == blogCategoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}