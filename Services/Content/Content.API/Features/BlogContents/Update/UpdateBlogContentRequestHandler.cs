using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using Content.API.Specifications.BlogContents;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.BlogContents.Update;

public class UpdateBlogContentRequestHandler(
    IBlogContentRepository blogContentRepository,
    IBlogCategoryRepository blogCategoryRepository,
    IStorage storage) : IRequestHandler<UpdateBlogContentRequest>
{
    public async Task Handle(UpdateBlogContentRequest request, CancellationToken cancellationToken)
    {
        var getBlogContentByIdSpecification = new GetBlogContentByIdSpecification(request.BlogContentId, null);
        var blogContent = blogContentRepository.Get(getBlogContentByIdSpecification);

        if (blogContent == null)
        {
            throw new BlogContentNotFoundException(ErrorMessages.BlogContentNotFound);
        }

        var blogCategorySpecification = new GetBlogCategoryByIdSpecification(request.BlogCategoryId);
        var blogCategory = blogCategoryRepository.Get(blogCategorySpecification);

        if (blogCategory == null)
        {
            throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }

        if (!string.Equals(blogContent.Slug, request.Slug, StringComparison.OrdinalIgnoreCase))
        {
            var existingUrl = blogContentRepository.Get(new GetBlogContentByUrlSpecification(request.Slug));
            if (existingUrl != null && existingUrl.BlogContentId != request.BlogContentId)
            {
                throw new BlogContentUrlAlreadyExistsException(ErrorMessages.BlogContentUrlAlready);
            }
        }

        var thumbnailUrl = request.ThumbnailImage != null
            ? await storage.UploadFileAsync("content-service/blog/content", $"{request.Title.GenerateSlug()}-thumbnail-{DateTime.UtcNow.Ticks}", request.ThumbnailImage)
            : blogContent.ThumbnailImageUrl;
        var coverUrl = request.CoverImage != null
            ? await storage.UploadFileAsync("content-service/blog/content", $"{request.Title.GenerateSlug()}-{DateTime.UtcNow.Date}", request.CoverImage)
            : blogContent.CoverImageUrl;


        blogContent.Update(request.BlogCategoryId, request.AuthorId, request.Title, request.Body, coverUrl,
            thumbnailUrl, request.Slug, request.ContentStatus, request.IsContentOfDay, request.ShowOnMainPage,
            request.Highlight, request.ModifiedBy, request.Description);
        blogContentRepository.Update(blogContent);
        await blogContentRepository.SaveAsync(cancellationToken);
    }
}