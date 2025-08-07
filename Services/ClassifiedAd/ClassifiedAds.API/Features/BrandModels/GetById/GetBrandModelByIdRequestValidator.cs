using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.GetById;

public class GetBrandModelByIdRequestValidator : AbstractValidator<GetBrandModelByIdRequest>
{
    public GetBrandModelByIdRequestValidator()
    {
        RuleFor(request => request.BrandModelId).NotEqual(Guid.Empty);
    }
}