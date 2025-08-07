using System.Text;
using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using Content.API.Specifications.BlogContents;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Get;

public class GetContentRequestHandler(
    IBlogContentRepository blogContentRepository,
    IBlogContentReactionRepository blogContentReactionRepository,
    IMapper mapper,
    IDistributedCache distributedCache)
    : IRequestHandler<GetContentRequest, Response<GetContentResponse>>
{
    public async Task<Response<GetContentResponse>> Handle(GetContentRequest request,
        CancellationToken cancellationToken)
    {
        BlogContent content;
        string cacheKey = CacheKeys.BlogContent(request.ContentId == null ? request.ContentSlug : request.ContentId.ToString());
        var bytes = await distributedCache.GetAsync(cacheKey);
        if (bytes != null)
        {
            content = JsonConvert.DeserializeObject<BlogContent>(Encoding.Default.GetString(bytes));
        }
        else
        {
            var contentSpecification =
                new GetBlogContentByIdSpecification(request.ContentId, request.ContentSlug, "Author", "BlogCategory");

            content = blogContentRepository.Get(contentSpecification);

            if (content == null || content.ContentStatus != BlogContentStatusType.Active)
            {
                throw new BlogContentNotFoundException(ErrorMessages.ContentNotFound);
            }
        }

        var getBlogContentReactionIfSelectedSpecification =
            new GetBlogContentReactionIfSelectedSpecification(content.BlogContentId, request.AccountId ?? Guid.Empty);
        var blogContentReaction = blogContentReactionRepository.Get(getBlogContentReactionIfSelectedSpecification);

        var result = mapper.Map<GetContentResponse>(content);
        var response = new Response<GetContentResponse>(result);
        result.SelectedReactionType = blogContentReaction?.ReactionType;

        content.IncreaseViewCount();
        blogContentRepository.Update(content);
        await blogContentRepository.SaveAsync(cancellationToken);

        return response;
    }
}