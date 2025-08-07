using Content.API.Constants;
using Content.API.Data.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sitemaps.Get;

public class GetSitemapDataRequestHandler(IBlogCategoryRepository blogCategoryRepository ,IBlogContentRepository blogContentRepository) : IRequestHandler<GetSitemapDataRequest, Response<GetSitemapDataResponse>>
{
    public async Task<Response<GetSitemapDataResponse>> Handle(GetSitemapDataRequest request, CancellationToken cancellationToken)
    {
        GetSitemapDataResponse response = new();
            ;
        switch (request.Module)
        {
            case SitemapModuleType.BlogCategory :
                response = new GetSitemapDataResponse()
                {
                    Module = request.Module,
                    Slugs = await blogCategoryRepository.GetBlogCategorySlugs(),
                };
                break;
            case SitemapModuleType.BlogContent :
                response = new GetSitemapDataResponse()
                {
                    Module = request.Module,
                    Slugs = await blogContentRepository.GetBlogSlugs(),
                };
                break;
                
        }

        return new Response<GetSitemapDataResponse>(response);
    }
}