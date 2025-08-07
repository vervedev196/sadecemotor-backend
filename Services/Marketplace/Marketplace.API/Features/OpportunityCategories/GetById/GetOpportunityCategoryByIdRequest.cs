using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetById
{
    public class GetOpportunityCategoryByIdRequest(Guid opportunityCategoryId) : IRequest<Response<GetOpportunityCategoryByIdResponse>>
    {
        public Guid OpportunityCategoryId { get; } = opportunityCategoryId;
    }
}
