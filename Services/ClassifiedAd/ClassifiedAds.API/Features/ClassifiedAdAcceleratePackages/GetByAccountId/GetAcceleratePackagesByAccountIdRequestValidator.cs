using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;

public class GetAcceleratePackagesByAccountIdRequestValidator : AbstractValidator<GetAcceleratePackagesByAccountIdRequest>
{
    public GetAcceleratePackagesByAccountIdRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0);
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty);
    }
}