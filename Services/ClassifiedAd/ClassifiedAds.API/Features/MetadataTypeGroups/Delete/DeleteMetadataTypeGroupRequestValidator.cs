using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Delete;

public class DeleteMetadataTypeGroupRequestValidator : AbstractValidator<DeleteMetadataTypeGroupRequest>
{
    public DeleteMetadataTypeGroupRequestValidator()
    {
        RuleFor(request => request.MetadataTypeGroupId).NotEqual(Guid.Empty);
    }
}