using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Delete
{
    public class DeleteOpportunityCategoryCampaignRequestHandler(IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository) : 
        IRequestHandler<DeleteOpportunityCategoryCampaignRequest>
    {
        public async Task Handle(DeleteOpportunityCategoryCampaignRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignSpecification = new GetCampaignByIdSpecification(request.OpportunityCategoryCampaignId);
            var opportunityCategoryCampaign = opportunityCategoryCampaignRepository.Get(opportunityCategoryCampaignSpecification);

            if (opportunityCategoryCampaign == null)
            {
                throw new OpportunityCategoryCampaignNotFoundException(ErrorMessages.OpportunityCategoryCampaignNotFound);
            }

            opportunityCategoryCampaign.Delete(request.DeletedBy);
            opportunityCategoryCampaignRepository.Update(opportunityCategoryCampaign);
            await opportunityCategoryCampaignRepository.SaveAsync(cancellationToken);
        }
    }
}
