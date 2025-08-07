using ClassifiedAds.API.Constants;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Sitemaps.Get;

public class GetSitemapDataRequest : IRequest<Response<GetSitemapDataResponse>>
{
    public SitemapModuleType Module { get; set; }
    public int? Page { get; set; }
}