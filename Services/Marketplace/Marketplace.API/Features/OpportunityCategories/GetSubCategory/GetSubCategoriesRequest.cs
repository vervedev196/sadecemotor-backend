using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategory;

public class GetSubCategoriesRequest(Guid? opportunityCategoryId) : IRequest<Response<List<GetSubCategoriesResponse>>>
{
    public Guid? OpportunityCategoryId { get; } = opportunityCategoryId;
}