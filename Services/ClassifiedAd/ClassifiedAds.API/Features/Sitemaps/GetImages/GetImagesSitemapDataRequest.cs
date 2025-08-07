using ClassifiedAds.API.Constants;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Sitemaps.GetImages;

public class GetImagesSitemapDataRequest : IRequest<Response<GetImagesSitemapDataResponse>>
{
    public SitemapImagesModuleType Module { get; set; }
    public int? Page { get; set; }
}