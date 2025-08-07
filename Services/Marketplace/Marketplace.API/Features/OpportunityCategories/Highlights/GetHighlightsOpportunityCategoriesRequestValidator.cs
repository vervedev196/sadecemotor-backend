using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.Highlights
{

    public class GetHighlightsOpportunityCategoriesRequestValidator : AbstractValidator<GetHighlightsOpportunityCategoriesRequest>
    {
        public GetHighlightsOpportunityCategoriesRequestValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).When(a => a.PageIndex.HasValue);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100).When(a => a.PageSize.HasValue);
            When(x => x.PageIndex.HasValue, () =>
            {
                RuleFor(x => x.PageSize)
                    .NotNull();
            });
            When(x => x.PageSize.HasValue, () =>
            {
                RuleFor(x => x.PageIndex)
                    .NotNull();
            });
        }
    }
}
