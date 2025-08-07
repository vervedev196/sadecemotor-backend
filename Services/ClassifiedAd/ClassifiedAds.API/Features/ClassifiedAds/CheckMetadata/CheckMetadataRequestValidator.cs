using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.CheckMetadata;

public class CheckMetadataRequestValidator : AbstractValidator<CheckMetadataRequest>
{
    public CheckMetadataRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}