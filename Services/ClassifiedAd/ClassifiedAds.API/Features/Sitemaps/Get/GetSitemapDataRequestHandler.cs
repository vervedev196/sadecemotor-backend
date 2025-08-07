using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Sitemaps.Get;

public class GetSitemapDataRequestHandler(IClassifiedAdRepository classifiedAdRepository) : IRequestHandler<GetSitemapDataRequest, Response<GetSitemapDataResponse>>
{
    public async Task<Response<GetSitemapDataResponse>> Handle(GetSitemapDataRequest request, CancellationToken cancellationToken)
    {
        GetSitemapDataResponse response = null;
            ;
        switch (request.Module)
        {
            case SitemapModuleType.ClassifiedAdFilter when request.Page == null:
                response = new GetSitemapDataResponse()
                {
                    Module = request.Module,
                    TotalPageCount = await classifiedAdRepository.GetClassifiedAdSitemapFilterPageCount()
                };
                break;
            case SitemapModuleType.ClassifiedAdFilter:
            {
                var data = await classifiedAdRepository.GetClassifiedAdSitemapFilter(request.Page.Value);
                response = new GetSitemapDataResponse
                {
                    Module = request.Module,
                    Page = request.Page,
                    Slugs = data,
                };
                break;
            }
            case SitemapModuleType.ClassifiedAdDetail when request.Page == null:
                response = new GetSitemapDataResponse()
                {
                    Module = request.Module,
                    TotalPageCount = await classifiedAdRepository.GetClassifiedAdSitemapForDetailPageCount()
                };
                break;
            case SitemapModuleType.ClassifiedAdDetail:
            {
                var data = await classifiedAdRepository.GetClassifiedAdSitemapForDetail(request.Page.Value);
                response = new GetSitemapDataResponse
                {
                    Module = request.Module,
                    Page = request.Page,
                    Slugs = data,
                };
                break;
            }
        }

        return new Response<GetSitemapDataResponse>(response);
    }
}