using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypeGroups.Create;

public class CreateMetadataTypeGroupRequestValidator : AbstractValidator<CreateMetadataTypeGroupRequest>
{
    public CreateMetadataTypeGroupRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty();
    }
}