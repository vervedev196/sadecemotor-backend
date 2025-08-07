using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;

namespace Marketplace.API.Features.OpportunityCategories.Delete
{
    public class DeleteOpportunityCategoryRequestHandler(IOpportunityCategoryRepository opportunityCategoryRepository) : IRequestHandler<DeleteOpportunityCategoryRequest>
    {
        public async Task Handle(DeleteOpportunityCategoryRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategorySpecification = new GetOpportunityCategoryByIdSpecification(request.OpportunityCategoryId);
            var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

            if (opportunityCategory == null)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            opportunityCategory.Delete(request.DeletedBy);
            opportunityCategoryRepository.Update(opportunityCategory);
            await opportunityCategoryRepository.SaveAsync(cancellationToken);
        }
    }
}
