using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetBySlug
{
    public class GetOpportunityCategoryBySlugRequest(string opportunityCategorySlug) : IRequest<Response<GetOpportunityCategoryBySlugResponse>>
    {
        public string OpportunityCategorySlug { get; } = opportunityCategorySlug;
    }
}
