using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.OpportunityCategories
{
    public sealed class GetOpportunityCategoryBySlugSpecification : BaseSpecification<OpportunityCategory>
    {
        public GetOpportunityCategoryBySlugSpecification(string opportunityCategorySlug, params string[] includes)
        {
            Criteria = opportunityCategory => EF.Functions.ILike(opportunityCategory.Slug, $"%{opportunityCategorySlug}%");

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }

        public GetOpportunityCategoryBySlugSpecification(Guid opportunityCategoryId, string opportunityCategorySlug, params string[] includes)
        {
            Criteria = opportunityCategory => opportunityCategory.OpportunityCategoryId != opportunityCategoryId &&
                                              EF.Functions.ILike(opportunityCategory.Slug, $"%{opportunityCategorySlug}%");

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
