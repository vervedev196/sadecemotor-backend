using FluentValidation;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAd;

public class ExternalCreateClassifiedAdValidator : AbstractValidator<ExternalCreateClassifiedAdRequest>
{
    public ExternalCreateClassifiedAdValidator()
    {
        RuleFor(request => request.BrandId).NotEqual(Guid.Empty);
        
        RuleFor(request => request.ModelId)
            .NotEqual(Guid.Empty)
            .When(request => request.ModelId.HasValue);
        
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.CityId).NotEqual(Guid.Empty);
        RuleFor(request => request.TownId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunicationPreference).IsInEnum();
    }
}