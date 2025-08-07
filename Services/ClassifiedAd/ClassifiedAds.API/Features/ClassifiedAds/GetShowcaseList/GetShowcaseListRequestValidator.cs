using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;

public class GetShowcaseRequestListValidator : AbstractValidator<GetShowcaseListRequest>
{
    public GetShowcaseRequestListValidator()
    {
    }
}