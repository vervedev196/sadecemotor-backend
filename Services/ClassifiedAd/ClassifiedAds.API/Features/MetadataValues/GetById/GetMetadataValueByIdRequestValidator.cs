using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataValues.GetById;

public class GetMetadataValueByIdRequestValidator : AbstractValidator<GetMetadataValueByIdRequest>
{
    public GetMetadataValueByIdRequestValidator()
    {
        RuleFor(request => request.MetadataValueId).NotEqual(Guid.Empty);
    }
}