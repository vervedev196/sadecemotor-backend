using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;

namespace Content.API.Features.BlogContents.RemoveThumbnailImage;

public class RemoveBlogContentThumbnailImageRequestHandler(IBlogContentRepository blogContentRepository) : IRequestHandler<RemoveBlogContentThumbnailImageRequest
>
{
    public async Task Handle(RemoveBlogContentThumbnailImageRequest request, CancellationToken cancellationToken)
    {
        var getBlogContentByIdSpecification = new GetBlogContentByIdSpecification(request.BlogContentId, null);
        var blogContent = blogContentRepository.Get(getBlogContentByIdSpecification);

        if (blogContent == null)
        {
            throw new BlogContentNotFoundException(ErrorMessages.BlogContentNotFound);
        }

        blogContent.RemoveThumbnailImage(request.ModifiedBy);
        blogContentRepository.Update(blogContent);

        await blogContentRepository.SaveAsync(cancellationToken);
    }
}