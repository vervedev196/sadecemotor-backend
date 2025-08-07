using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Search;

public class SearchMetadataTypeGroupRequestValidator : AbstractValidator<SearchMetadataTypeGroupRequest>
{
    public SearchMetadataTypeGroupRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThan(0);
        RuleFor(request => request.PageSize).GreaterThan(0);
    }
}