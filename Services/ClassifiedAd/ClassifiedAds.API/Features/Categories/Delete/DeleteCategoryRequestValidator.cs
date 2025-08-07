using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.Delete;

public class DeleteCategoryRequestValidator : AbstractValidator<DeleteCategoryRequest>
{
    public DeleteCategoryRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEmpty();
    }
}