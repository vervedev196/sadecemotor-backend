using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategories
{
    public sealed class GetOpportunityCategoryByIdSpecification : BaseSpecification<OpportunityCategory>
    {
        public GetOpportunityCategoryByIdSpecification(Guid opportunityCategoryId, params string[] includes)
        {
            Criteria = opportunityCategory => opportunityCategory.OpportunityCategoryId == opportunityCategoryId;

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
