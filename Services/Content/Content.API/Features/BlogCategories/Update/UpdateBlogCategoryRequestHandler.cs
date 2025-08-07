using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using MediatR;

namespace Content.API.Features.BlogCategories.Update;

public class UpdateBlogCategoryRequestHandler(IBlogCategoryRepository blogCategoryRepository) : IRequestHandler<UpdateBlogCategoryRequest>
{
    public async Task Handle(UpdateBlogCategoryRequest request, CancellationToken cancellationToken)
    {
        var brandModelSpecification = new GetBlogCategoryByIdSpecification(request.BlogCategoryId);
        var brandModel = blogCategoryRepository.Get(brandModelSpecification);

        if (brandModel == null)
        {
            throw new BlogCategoryNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }

        brandModel.Update(request.Name, request.ParentBlogCategoryId, request.ModifiedBy);
        blogCategoryRepository.Update(brandModel);
        await blogCategoryRepository.SaveAsync(cancellationToken);

    }
}