using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using Content.API.Specifications.BlogContents;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Create;

public class CreateBlogContentRequestHandler(IBlogContentRepository blogContentRepository, IBlogCategoryRepository blogCategoryRepository, IStorage storage, IMapper mapper)
    : IRequestHandler<CreateBlogContentRequest, Response<CreateBlogContentResponse>>
{
    public async Task<Response<CreateBlogContentResponse>> Handle(CreateBlogContentRequest request,
        CancellationToken cancellationToken)
    {
        var blogCategorySpecification = new GetBlogCategoryByIdSpecification(request.BlogCategoryId);
        var blogCategory = blogCategoryRepository.Get(blogCategorySpecification);

        if (blogCategory == null)
        {
            throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }
        
        var existingUrl = blogContentRepository.Get(new GetBlogContentByUrlSpecification(request.Slug));
        if (existingUrl != null)
        {
            throw new BlogContentUrlAlreadyExistsException(ErrorMessages.BlogContentUrlAlready);
        }

        var thumbnailUrl = request.ThumbnailImage != null
            ? await storage.UploadFileAsync("content-service/blog/content", $"{request.Title.GenerateSlug()}-thumbnail", request.ThumbnailImage)
            : string.Empty;
        var coverUrl = request.CoverImage != null
            ? await storage.UploadFileAsync("content-service/blog/content", $"{request.Title.GenerateSlug()}", request.CoverImage)
            : string.Empty;

        var blogContent = new BlogContent(request.BlogCategoryId, request.AuthorId ?? null, request.Title, request.Description , request.Body, coverUrl, thumbnailUrl, request.Slug, request.ContentStatus, request.IsContentOfDay, request.ShowOnMainPage, request.Highlight, request.CreatedBy);
        blogContentRepository.Add(blogContent);
        await blogContentRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateBlogContentResponse>(blogContent);
        var response = new Response<CreateBlogContentResponse>(result);

        return response;
    }
}