using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;

public class GetAccountClassifiedAdsRequest() : IRequest<PagedResponse<GetAccountClassifiedAdsResponse>>
{
    internal Guid AccountId { get; set; }
    public bool IsActive { get; set; } = true;
    public ClassifiedAdFilterOrder OrderBy { get; set; }
    public CategoryType? CategoryType { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}