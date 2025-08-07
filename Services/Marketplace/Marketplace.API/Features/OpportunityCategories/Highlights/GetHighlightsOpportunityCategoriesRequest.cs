using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.Highlights;

public class GetHighlightsOpportunityCategoriesRequest : IRequest<PagedResponse<GetHighlightsOpportunityCategoriesResponse>>
{
    public bool ShowOnHomepage { get; set; }
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
}