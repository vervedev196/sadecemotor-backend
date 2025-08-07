using FluentValidation;

namespace ClassifiedAds.API.Features.External.UpdateClassifiedAd;

public class ExternalUpdateClassifiedAdRequestValidator : AbstractValidator<ExternalUpdateClassifiedAdRequest>
{
    public ExternalUpdateClassifiedAdRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}