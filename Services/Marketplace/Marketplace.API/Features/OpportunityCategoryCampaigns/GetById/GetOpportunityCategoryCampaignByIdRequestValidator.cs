using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetById
{
    public class GetOpportunityCategoryCampaignByIdRequestValidator : AbstractValidator<GetOpportunityCategoryCampaignByIdRequest>
    {
        public GetOpportunityCategoryCampaignByIdRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryCampaignId).NotEqual(Guid.Empty);
        }
    }
}
