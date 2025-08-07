using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetAllParentCategoriesSpecification : BaseSpecification<Category>
{
    public GetAllParentCategoriesSpecification(params string[] includes)
    {
        Criteria = category => !category.ParentCategoryId.HasValue;

        ApplyOrderBy(category => category.Order);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}