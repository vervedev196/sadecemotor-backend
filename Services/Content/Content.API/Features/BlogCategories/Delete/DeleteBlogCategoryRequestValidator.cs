using FluentValidation;

namespace Content.API.Features.BlogCategories.Delete;

public class DeleteBlogCategoryRequestValidator : AbstractValidator<DeleteBlogCategoryRequest>
{
    public DeleteBlogCategoryRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}