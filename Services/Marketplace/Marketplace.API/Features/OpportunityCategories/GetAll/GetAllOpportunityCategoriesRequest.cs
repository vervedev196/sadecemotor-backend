using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetAll
{
    public class GetAllOpportunityCategoriesRequest : IRequest<PagedResponse<GetAllOpportunityCategoriesResponse>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
