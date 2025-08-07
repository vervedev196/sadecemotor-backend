using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;

public sealed class SearchMetadataTypeGroupsSpecification : BaseSpecification<MetadataTypeGroup>
{
    public SearchMetadataTypeGroupsSpecification(string name, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<MetadataTypeGroup>(true);

        if (!string.IsNullOrEmpty(name))
        {
            Criteria = Criteria.And(m => EF.Functions.ILike(m.Name, $"%{name}%"));
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderBy(o => o.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}