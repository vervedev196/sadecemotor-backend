using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.GetSubCategoryBySlug;

public class GetSubCategoriesBySlugRequest(string slug) : IRequest<Response<List<GetSubCategoriesBySlugResponse>>>
{
    public string? Slug { get; } = slug;
}