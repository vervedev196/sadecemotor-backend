using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using MediatR;

namespace Marketplace.API.Features.OpportunityCategories.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryRequestHandler(
    IOpportunityCategoryRepository opportunityCategoryRepository) : IRequestHandler<ChangeStatusOpportunityCategoryRequest>
    {
        public async Task Handle(ChangeStatusOpportunityCategoryRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategorySpecification = new GetOpportunityCategoryByIdSpecification(request.OpportunityCategoryId);
            var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

            if (opportunityCategory == null)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            opportunityCategory.ChangeStatusType(request.StatusType, request.ModifiedBy);

            opportunityCategoryRepository.Update(opportunityCategory);
            await opportunityCategoryRepository.SaveAsync(cancellationToken);
        }
    }
}
