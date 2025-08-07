using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;

public class GetShowcaseListRequest() : IRequest<PagedResponse<GetShowcaseListResponse>>
{
    public CategoryType? CategoryType { get; set; }
    public Guid? CityId { get; set; }
    public Guid? TownId { get; set; }
    public int? DateRangeByDay { get; set; }
    public bool? OnlyNewListings { get; set; }
    public bool? OnlyIndividualSeller { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 15;

}