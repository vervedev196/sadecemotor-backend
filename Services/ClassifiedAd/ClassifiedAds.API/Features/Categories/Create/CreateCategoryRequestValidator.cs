using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.Create;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
        RuleFor(request => request.CategoryType).NotEmpty().IsInEnum();
        RuleFor(request => request.Order).NotNull();
    }
}