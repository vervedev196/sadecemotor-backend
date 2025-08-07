using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class SearchCategoriesSpecification : BaseSpecification<Category>
{
    public SearchCategoriesSpecification(bool? requestGetMainCategories, string? searchText,
        CategoryType? categoryType, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Category>(true);
        
        if (requestGetMainCategories.HasValue && requestGetMainCategories.Value)
        {
            Criteria = Criteria.And(category => !category.ParentCategoryId.HasValue);
        }
        
        if (!string.IsNullOrEmpty(searchText))
        {
            Criteria = Criteria.And(category => category.Name.Contains(searchText));
        }
        
        if (categoryType.HasValue)
        {
            Criteria = Criteria.And(category => category.CategoryType == categoryType && category.ParentCategoryId != null);
        }

        ApplyOrderBy(category => category.Name);
        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}