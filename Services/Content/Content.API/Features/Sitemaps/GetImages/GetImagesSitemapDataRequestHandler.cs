using Content.API.Constants;
using Content.API.Data.Interfaces;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sitemaps.GetImages;

public class GetImagesSitemapDataRequestHandler(IBlogCategoryRepository blogCategoryRepository ,IBlogContentRepository blogContentRepository) : IRequestHandler<GetImagesSitemapDataRequest, Response<GetImagesSitemapDataResponse>>
{
    public async Task<Response<GetImagesSitemapDataResponse>> Handle(GetImagesSitemapDataRequest request, CancellationToken cancellationToken)
    {
        GetImagesSitemapDataResponse response = new();
            ;
        switch (request.Module)
        {
            case SitemapImagesModuleType.BlogCategoryImage :
                var categoryImages = await blogCategoryRepository.GetBlogCategoryImageSlugs();
                response = new GetImagesSitemapDataResponse()
                {
                    Module = request.Module,
                    Pages = categoryImages.Where(w => w.Value.Any(a => !string.IsNullOrEmpty(a))).Select(s => new ImagesSitemapData
                    {
                        Slug = s.Key,
                        ImageUrls = s.Value.Select(s => s.ToAbsoluteUrl()).ToList()
                    }).ToList()
                };
                break;
            case SitemapImagesModuleType.BlogContentImage :
                var contentImages = await blogContentRepository.GetBlogImagesSlugs();
                response = new GetImagesSitemapDataResponse()
                {
                    Module = request.Module,
                    Pages = contentImages.Where(w => w.Value.Any(a => !string.IsNullOrEmpty(a))).Select(s => new ImagesSitemapData
                    {
                        Slug = s.Key,
                        ImageUrls = s.Value.Where(s => !string.IsNullOrEmpty(s)).Select(s => s.ToAbsoluteUrl()).ToList()
                    }).ToList()
                };
                break;
                
        }

        return new Response<GetImagesSitemapDataResponse>(response);
    }
}