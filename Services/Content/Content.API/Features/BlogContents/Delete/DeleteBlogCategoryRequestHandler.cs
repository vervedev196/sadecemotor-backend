using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;

namespace Content.API.Features.BlogContents.Delete;

public class DeleteBlogContentRequestHandler(IBlogContentRepository BlogContentRepository) : IRequestHandler<DeleteBlogContentRequest>
{
    public async Task Handle(DeleteBlogContentRequest request, CancellationToken cancellationToken)
    {
        //var BlogContentSpecification = new GetBlogContentByIdSpecification(request.Id);
        //var BlogContent = BlogContentRepository.Get(BlogContentSpecification);

        //if (BlogContent == null)
        //{
        //    throw new BlogContentNotFoundException(ErrorMessages.BlogContentNotFound);
        //}

        //BlogContentRepository.Remove(BlogContent);
        //await BlogContentRepository.SaveAsync(cancellationToken);
    }
}