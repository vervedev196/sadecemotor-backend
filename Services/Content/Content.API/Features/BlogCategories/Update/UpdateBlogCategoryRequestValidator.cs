using FluentValidation;

namespace Content.API.Features.BlogCategories.Update;

public class UpdateBlogCategoryRequestValidator : AbstractValidator<UpdateBlogCategoryRequest>
{
    public UpdateBlogCategoryRequestValidator()
    {
        RuleFor(request => request.ParentBlogCategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}