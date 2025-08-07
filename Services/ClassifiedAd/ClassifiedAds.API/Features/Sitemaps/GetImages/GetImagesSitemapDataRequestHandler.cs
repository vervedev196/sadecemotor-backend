using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Sitemaps.GetImages;

public class GetSitemapDataRequestHandler(IClassifiedAdRepository classifiedAdRepository) : IRequestHandler<GetImagesSitemapDataRequest, Response<GetImagesSitemapDataResponse>>
{
    public async Task<Response<GetImagesSitemapDataResponse>> Handle(GetImagesSitemapDataRequest request, CancellationToken cancellationToken)
    {
        GetImagesSitemapDataResponse response = null;
            ;
        switch (request.Module)
        {
            case SitemapImagesModuleType.ClassifiedAdImages when request.Page == null:
                response = new GetImagesSitemapDataResponse()
                {
                    Module = request.Module,
                    TotalPageCount = await classifiedAdRepository.GetClassifiedAdSitemapForDetailPageCount()
                };
                break;
            case SitemapImagesModuleType.ClassifiedAdImages:
            {
                var data = await classifiedAdRepository.GetClassifiedAdImageSitemapForDetail(request.Page.Value);
                response = new GetImagesSitemapDataResponse
                {
                    Module = request.Module,
                    Page = request.Page,
                    Pages = data.Select(s => new ImagesSitemapData
                    {
                        Slug = s.Key,
                        ImageUrls = s.Value.Select(s => s.ToAbsoluteUrl()).ToList()
                    }).ToList()
                };
                break;
            }
        }

        return new Response<GetImagesSitemapDataResponse>(response);
    }
}