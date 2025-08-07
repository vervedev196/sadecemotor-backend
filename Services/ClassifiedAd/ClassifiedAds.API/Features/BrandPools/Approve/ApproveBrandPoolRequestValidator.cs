using FluentValidation;

namespace ClassifiedAds.API.Features.BrandPools.Approve;

public class ApproveBrandPoolRequestValidator : AbstractValidator<ApproveBrandPoolRequest>
{
    public ApproveBrandPoolRequestValidator()
    {
        RuleFor(request => request.BrandPoolId).NotEqual(Guid.Empty);
    }
}