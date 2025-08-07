using SadeceMotor.Shared.EntityFramework.Abstractions;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategories
{
    public sealed class GetOpportunityCategoryByNameSpecification : BaseSpecification<OpportunityCategory>
    {
        public GetOpportunityCategoryByNameSpecification(string opportunityCategoryName, params string[] includes)
        {
            Criteria = opportunityCategory => EF.Functions.ILike(opportunityCategory.Name, $"%{opportunityCategoryName}%");

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }

        public GetOpportunityCategoryByNameSpecification(Guid opportunityCategoryId, string opportunityCategoryName, params string[] includes)
        {
            Criteria = opportunityCategory => opportunityCategory.OpportunityCategoryId != opportunityCategoryId && 
                                              EF.Functions.ILike(opportunityCategory.Name, $"%{opportunityCategoryName}%");

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
