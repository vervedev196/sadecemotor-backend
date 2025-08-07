using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataForms.Search;

public class SearchMetadataFormsRequestValidator : AbstractValidator<SearchMetadataFormsRequest>
{
    public SearchMetadataFormsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0);
    }
}