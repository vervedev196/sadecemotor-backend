using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypes.GetById;

public class GetMetadataTypeByIdRequestValidator : AbstractValidator<GetMetadataTypeByIdRequest>
{
    public GetMetadataTypeByIdRequestValidator()
    {
        RuleFor(request => request.MetadataTypeId).NotEqual(Guid.Empty);
    }
}