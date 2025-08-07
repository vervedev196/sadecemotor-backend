using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetMainCategoryByTypeSpecification : BaseSpecification<Category>
{
    public GetMainCategoryByTypeSpecification(CategoryType categoryType, params string[] includes)
    {
        Criteria = category => category.CategoryType == categoryType && category.ParentCategoryId == null;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}


public sealed class GetAllCategoriesByTypeSpecification : BaseSpecification<Category>
{
    public GetAllCategoriesByTypeSpecification(CategoryType? categoryType, params string[] includes)
    {
        Criteria = category => category.CategoryType == categoryType && category.ParentCategoryId != null;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}