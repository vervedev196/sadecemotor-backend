using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogCategories;

public sealed class GetAllBlogCategoriesSpecification : BaseSpecification<BlogCategory>
{
    public GetAllBlogCategoriesSpecification(params string[] includes)
    {
        Criteria = category => category.ParentBlogCategoryId == null;
        
        ApplyNoTrack(true);
        ApplyOrderBy(blogCategory => blogCategory.Name);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}