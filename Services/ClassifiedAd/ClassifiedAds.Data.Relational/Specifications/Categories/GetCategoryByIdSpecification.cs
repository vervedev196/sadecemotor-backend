using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetCategoryByIdSpecification : BaseSpecification<Category>
{
    public GetCategoryByIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = category => category.CategoryId == categoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}