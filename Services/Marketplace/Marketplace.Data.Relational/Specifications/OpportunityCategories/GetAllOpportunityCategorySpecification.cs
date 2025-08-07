using LinqKit;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using System.Drawing.Printing;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategories;

public sealed class GetAllOpportunityCategorySpecification : BaseSpecification<OpportunityCategory>
{
    public GetAllOpportunityCategorySpecification(int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<OpportunityCategory>(true);

        ApplyNoTrack(true);
        ApplyOrderBy(a => a.Name);

        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetAllOpportunityCategorySpecification(bool showOnHomePage, int? pageIndex, int? pageSize, params string[] includes)
    {
        Criteria = opportunityCategory => opportunityCategory.StatusType == StatusType.Active &&
                   opportunityCategory.OpportunityCategoryCampaigns.Any(x => x.StatusType == StatusType.Active);

        if(showOnHomePage)
        {
            Criteria = Criteria.And(a => a.ShowOnHomepage == true);
        }

        ApplyNoTrack(true);
        ApplyOrderBy(a => a.Order.HasValue);
        ApplyOrderBy(a => a.Order);

        if (pageIndex.HasValue && pageSize.HasValue)
        {
            ApplyPaging(pageIndex.Value, pageSize.Value);
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}