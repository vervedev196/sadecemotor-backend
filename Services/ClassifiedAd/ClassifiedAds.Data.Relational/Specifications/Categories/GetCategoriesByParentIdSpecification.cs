using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetCategoriesByParentIdSpecification : BaseSpecification<Category>
{
    public GetCategoriesByParentIdSpecification(Guid parentCategoryId, params string[] includes)
    {
        Criteria = category => category.ParentCategoryId == parentCategoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}