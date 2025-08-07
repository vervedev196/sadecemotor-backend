using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using MediatR;

namespace Content.API.Features.BlogCategories.Delete;

public class DeleteBlogCategoryRequestHandler(IBlogCategoryRepository blogCategoryRepository) : IRequestHandler<DeleteBlogCategoryRequest>
{
    public async Task Handle(DeleteBlogCategoryRequest request, CancellationToken cancellationToken)
    {
        var blogCategorySpecification = new GetBlogCategoryByIdSpecification(request.Id);
        var blogCategory = blogCategoryRepository.Get(blogCategorySpecification);

        if (blogCategory == null)
        {
            throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }

        blogCategoryRepository.Remove(blogCategory);
        await blogCategoryRepository.SaveAsync(cancellationToken);
    }
}