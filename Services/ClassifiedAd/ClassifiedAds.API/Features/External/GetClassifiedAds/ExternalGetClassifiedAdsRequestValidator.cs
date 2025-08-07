using FluentValidation;

namespace ClassifiedAds.API.Features.External.GetClassifiedAds
{
    public class ExternalGetClassifiedAdsRequestValidator : AbstractValidator<ExternalGetClassifiedAdsRequest>
    {
        public ExternalGetClassifiedAdsRequestValidator()
        {
            RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
            RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
            RuleFor(request => request.Email).EmailAddress().NotNull().NotEmpty();
        }
    }
}
