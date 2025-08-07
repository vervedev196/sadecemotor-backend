using FluentValidation;

namespace ClassifiedAds.API.Features.BrandModels.GetAll;

public class GetAllBrandModelsRequestValidator : AbstractValidator<GetAllBrandModelsRequest>
{
    public GetAllBrandModelsRequestValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
    }
}