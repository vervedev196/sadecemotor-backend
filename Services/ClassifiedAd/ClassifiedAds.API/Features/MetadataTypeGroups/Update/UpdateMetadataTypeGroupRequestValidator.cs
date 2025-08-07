using ClassifiedAds.API.Features.MetadataValues.Update;
using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Update;

public class UpdateMetadataTypeGroupRequestValidator : AbstractValidator<UpdateMetadataTypeGroupRequest>
{
    public UpdateMetadataTypeGroupRequestValidator()
    {
        RuleFor(request => request.MetadataTypeGroupId).NotEqual(Guid.Empty);
        RuleFor(request => request.Name).NotEmpty();
    }
}