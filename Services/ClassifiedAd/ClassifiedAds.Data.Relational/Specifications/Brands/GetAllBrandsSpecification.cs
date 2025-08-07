using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetAllBrandsSpecification : BaseSpecification<Brand>
{
    public GetAllBrandsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Brand>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}