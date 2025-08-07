using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.Search;

public class SearchMetadataValueRequestValidator : AbstractValidator<SearchMetadataValueRequest>
{
    public SearchMetadataValueRequestValidator()
    {
        RuleFor(request => request.MetadataTypeId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0);
    }
}