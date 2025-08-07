using LinqKit;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.Companies;

public class GetCompanyByFilterSpecification : BaseSpecification<Company>
{
    public GetCompanyByFilterSpecification(string? searchTern, Guid? cityId, Guid? townId, StatusType? statusType,
        int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Company>(true);

        if (!string.IsNullOrEmpty(searchTern))
        {
            Criteria = Criteria.And(company => EF.Functions.ILike(company.Name, $"%{searchTern}%"));
        }

        if (cityId.HasValue)
        {
            Criteria = Criteria.And(company => company.CityId == cityId);
        }

        if (townId.HasValue)
        {
            Criteria = Criteria.And(company => company.TownId == townId);
        }

        if (statusType.HasValue)
        {
            Criteria = Criteria.And(company => company.StatusType == statusType);
        }

        ApplyNoTrack(true);
        ApplyPaging(pageIndex, pageSize);
        ApplyOrderBy(o => o.Name);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}