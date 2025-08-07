using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;

public class GetSummaryByMotorcycleModelIdsRequestValidator : AbstractValidator<GetSummaryByMotorcycleModelIdsRequest>
{
    public GetSummaryByMotorcycleModelIdsRequestValidator()
    {
        RuleFor(x => x.MotorcycleModelIds).NotEmpty().Must(m => m.Count <= 4);
    }
}