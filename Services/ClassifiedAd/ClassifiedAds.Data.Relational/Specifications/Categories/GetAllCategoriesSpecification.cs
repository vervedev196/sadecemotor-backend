using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetAllCategoriesSpecification : BaseSpecification<Category>
{
    public GetAllCategoriesSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Category>(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}