using FluentValidation;

namespace Content.API.Features.BlogCategories.Create;

public class CreateBlogCategoryRequestValidator : AbstractValidator<CreateBlogCategoryRequest>
{
    public CreateBlogCategoryRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
    }
}