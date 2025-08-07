using System.Text;
using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetAll;

public class GetAllBlogContentsRequestHandler(IBlogContentRepository BlogContentRepository, IDistributedCache distributedCache, IMapper mapper) : IRequestHandler<GetAllBlogContentsRequest, PagedResponse<GetAllBlogContentsResponse>>
{
    public async Task<PagedResponse<GetAllBlogContentsResponse>> Handle(GetAllBlogContentsRequest request, CancellationToken cancellationToken)
    {
        var blogContents = await GetBlogList(request);

        if (blogContents == null)
        {
            return new PagedResponse<GetAllBlogContentsResponse>([], 0, request.PageIndex, request.PageSize);
        }
        
        if(request.CategorySlug != null)
        {
            blogContents = blogContents.Where(x => x.Category.Slug == request.CategorySlug).ToList();
        }

        if (request.CategoryId != null)
        {
            blogContents = blogContents.Where(x => x.Category.Id == request.CategoryId).ToList();
        }
        
        if (request.ReferenceContentId != null)
        {
            blogContents = blogContents.Where(x => x.Id != request.ReferenceContentId).ToList();
        }

        blogContents = request.Order switch
        {
            ContentOrderType.Newest => blogContents.OrderByDescending(b => b.PublishedDate).ToList(),
            ContentOrderType.Oldest => blogContents.OrderBy(b => b.PublishedDate).ToList(),
            ContentOrderType.MostRead => blogContents.OrderByDescending(b => b.ViewCount).ToList(),
            _ => blogContents
        };

        if (blogContents.Count == 0)
        {
            throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }
        
        var totalCount = blogContents.Count;
        var result = blogContents.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
        
        var response = new PagedResponse<GetAllBlogContentsResponse>(result, totalCount, request.PageIndex, request.PageSize);

        return response;
    }
    
    private async Task<List<GetAllBlogContentsResponse>?> GetBlogList(GetAllBlogContentsRequest request)
    {
        const string cacheKey = "BlogContents";
        var cache = await distributedCache.GetAsync(cacheKey);
        if (cache != null)
        {
            return JsonConvert.DeserializeObject<List<GetAllBlogContentsResponse>>(Encoding.Default.GetString(cache));
        }
        var blogContentSpecification =
            new GetAllBlogContentsSpecification("Author", "BlogCategory");
        
        var blogContents = BlogContentRepository.GetAll(blogContentSpecification);
        var mappedBlogContents = mapper.Map<List<GetAllBlogContentsResponse>>(blogContents);
        
        var cacheEntryOptions = new DistributedCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
        await distributedCache.SetStringAsync(cacheKey, JsonConvert.SerializeObject(mappedBlogContents), cacheEntryOptions);
        
        return mappedBlogContents;
    }
}