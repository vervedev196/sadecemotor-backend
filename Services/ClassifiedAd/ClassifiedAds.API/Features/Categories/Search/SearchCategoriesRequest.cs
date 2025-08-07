using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.Search;

public class SearchCategoriesRequest : IRequest<PagedResponse<SearchCategoriesResponse>>
{
    public bool? GetMainCategories { get; set; }
    public string SearchTerm { get; set; }
    public CategoryType? CategoryType { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}