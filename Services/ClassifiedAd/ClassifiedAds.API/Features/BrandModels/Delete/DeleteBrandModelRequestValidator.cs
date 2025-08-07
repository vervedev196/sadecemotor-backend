using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.Delete;

public class DeleteBrandModelRequestValidator : AbstractValidator<DeleteBrandModelRequest>
{
    public DeleteBrandModelRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}