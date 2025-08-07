using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;

public class GetMetadataValueByMetadataTypeIdRequestValidator : AbstractValidator<GetMetadataValueByMetadataTypeIdRequest>
{
    public GetMetadataValueByMetadataTypeIdRequestValidator()
    {
        RuleFor(request => request.MetadataTypeId).NotEqual(Guid.Empty);
    }
}