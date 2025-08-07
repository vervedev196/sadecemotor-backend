using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Motorcycles;

public class SearchMotorcycleSpecification : BaseSpecification<Motorcycle>
{
    public SearchMotorcycleSpecification(string? searchText, Guid? brandId,
        Guid? brandModelId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Motorcycle>(true);

        if (!string.IsNullOrEmpty(searchText))
        {
            Criteria = Criteria.And(motorcycle => motorcycle.Name.Contains(searchText));
        }

        if (brandId.HasValue)
        {
            Criteria = Criteria.And(motorcycle => motorcycle.BrandId == brandId.Value);
        }

        if (brandModelId.HasValue)
        {
            Criteria = Criteria.And(motorcycle => motorcycle.BrandModelId == brandModelId.Value);
        }

        ApplyOrderBy(motorcycle => motorcycle.Name);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}