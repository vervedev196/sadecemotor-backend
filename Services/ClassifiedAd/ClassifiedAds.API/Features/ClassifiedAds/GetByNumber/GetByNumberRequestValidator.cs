using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;

public class GetByNumberRequestValidator : AbstractValidator<GetByNumberRequest>
{
    public GetByNumberRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdNumber).GreaterThanOrEqualTo(1000000000);
    }
}