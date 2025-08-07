using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetById
{
    public class GetOpportunityCategoryByIdRequestHandler(
            IOpportunityCategoryRepository opportunityCategoryRepository,
            IMapper mapper) : IRequestHandler<GetOpportunityCategoryByIdRequest, Response<GetOpportunityCategoryByIdResponse>>
    {
        public Task<Response<GetOpportunityCategoryByIdResponse>> Handle(GetOpportunityCategoryByIdRequest request, CancellationToken cancellationToken)
        {
            var opportunityCategorySpecification = new GetOpportunityCategoryByIdSpecification(request.OpportunityCategoryId);
            var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

            if (opportunityCategory == null)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            var result = mapper.Map<GetOpportunityCategoryByIdResponse>(opportunityCategory);
            var response = new Response<GetOpportunityCategoryByIdResponse>(result);

            return Task.FromResult(response);
        }
    }
}
