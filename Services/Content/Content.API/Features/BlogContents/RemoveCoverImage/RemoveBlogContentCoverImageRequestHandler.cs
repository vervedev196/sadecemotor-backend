using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;

namespace Content.API.Features.BlogContents.RemoveCoverImage;

public class RemoveBlogContentCoverImageRequestHandler(IBlogContentRepository blogContentRepository) : IRequestHandler<RemoveBlogContentCoverImageRequest>
{
    public async Task Handle(RemoveBlogContentCoverImageRequest request, CancellationToken cancellationToken)
    {
        var getBlogContentByIdSpecification = new GetBlogContentByIdSpecification(request.BlogContentId, null);
        var blogContent = blogContentRepository.Get(getBlogContentByIdSpecification);

        if (blogContent == null)
        {
            throw new BlogContentNotFoundException(ErrorMessages.BlogContentNotFound);
        }

        blogContent.RemoveCoverImage(request.ModifiedBy);
        blogContentRepository.Update(blogContent);

        await blogContentRepository.SaveAsync(cancellationToken);
    }
}