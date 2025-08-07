using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdFilters;

public sealed class GetClassifiedAdFiltersByTypeSpecification : BaseSpecification<ClassifiedAdFilter>
{
    public GetClassifiedAdFiltersByTypeSpecification(ClassifiedAdFilterType type)
    {
        Criteria = PredicateBuilder.New<ClassifiedAdFilter>(x => x.FilterType == type);
        
        ApplyOrderBy(o => o.Order);
    }
}