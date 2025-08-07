using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using MediatR;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryCampaignRequestHandler(
           IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository) : IRequestHandler<ChangeStatusOpportunityCategoryCampaignRequest>
    {
        public async Task Handle(ChangeStatusOpportunityCategoryCampaignRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategoryCampaignSpecification = new GetCampaignByIdSpecification(request.Id);
            var opportunityCategoryCampaign = opportunityCategoryCampaignRepository.Get(opportunityCategoryCampaignSpecification);

            if (opportunityCategoryCampaign == null)
            {
                throw new OpportunityCategoryCampaignNotFoundException(ErrorMessages.OpportunityCategoryCampaignNotFound);
            }

            opportunityCategoryCampaign.UpdateStatusType(request.StatusType, request.ModifiedBy);

            opportunityCategoryCampaignRepository.Update(opportunityCategoryCampaign);
            await opportunityCategoryCampaignRepository.SaveAsync(cancellationToken);
        }
    }
}
