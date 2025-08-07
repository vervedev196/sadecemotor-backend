using LinqKit;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategories;

public sealed class GetSubOpportunityCategorySpecification : BaseSpecification<OpportunityCategory>
{
    public GetSubOpportunityCategorySpecification(Guid? parentCategoryId)
    {
        Criteria = opportunityCategory => opportunityCategory.StatusType == StatusType.Active 
                                          && opportunityCategory.ParentId == parentCategoryId;

        ApplyNoTrack(true);
        ApplyOrderBy(a => a.Name);
    }
}