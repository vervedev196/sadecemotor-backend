using FluentValidation;

namespace ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;

public class GetActivePassiveAcceleratePackageGroupByDateRequestValidator : AbstractValidator<GetActivePassiveAcceleratePackageGroupByDateRequest>
{
    public GetActivePassiveAcceleratePackageGroupByDateRequestValidator()
    {
        RuleFor(p => p.DateGroup).IsInEnum();
    }
}