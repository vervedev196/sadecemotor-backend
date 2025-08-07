using FluentValidation;

namespace ClassifiedAds.API.Features.BrandPools.GetByClassifiedAdId;

public class GetBrandPoolByClassifiedAdIdRequestValidator : AbstractValidator<GetBrandPoolByClassifiedAdIdRequest>
{
    public GetBrandPoolByClassifiedAdIdRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}