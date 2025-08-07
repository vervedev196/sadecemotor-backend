using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Highlights
{
    public class GetHighlightsOpportunityCategoryCampaignsRequestValidator : AbstractValidator<GetHighlightsOpportunityCategoryCampaignsRequest>
    {
        public GetHighlightsOpportunityCategoryCampaignsRequestValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).When(a => !a.ShowOnHomepage);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100).When(a => !a.ShowOnHomepage);
        }
    }
}
