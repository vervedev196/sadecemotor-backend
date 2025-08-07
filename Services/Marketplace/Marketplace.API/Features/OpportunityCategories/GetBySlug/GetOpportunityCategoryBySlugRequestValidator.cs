using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.GetBySlug
{
    public class GetOpportunityCategoryBySlugRequestValidator : AbstractValidator<GetOpportunityCategoryBySlugRequest>
    {
        public GetOpportunityCategoryBySlugRequestValidator()
        {
            RuleFor(x => x.OpportunityCategorySlug).NotEmpty();
        }
    }
}
