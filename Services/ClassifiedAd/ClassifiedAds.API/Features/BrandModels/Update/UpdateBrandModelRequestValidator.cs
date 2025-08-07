using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.Update;

public class UpdateBrandModelRequestValidator : AbstractValidator<UpdateBrandModelRequest>
{
    public UpdateBrandModelRequestValidator()
    {
        RuleFor(request => request.BranModelId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
        RuleFor(request => request.Slug).NotEmpty();
    }
}