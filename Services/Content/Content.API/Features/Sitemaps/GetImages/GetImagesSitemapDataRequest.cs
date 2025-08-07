using Content.API.Constants;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sitemaps.GetImages;


public class GetImagesSitemapDataRequest : IRequest<Response<GetImagesSitemapDataResponse>>
{
    public SitemapImagesModuleType Module { get; set; }
}