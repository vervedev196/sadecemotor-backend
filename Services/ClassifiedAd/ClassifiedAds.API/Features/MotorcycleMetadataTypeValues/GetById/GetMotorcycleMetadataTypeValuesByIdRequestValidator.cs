using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;

public class
    GetMotorcycleMetadataTypeValuesByIdRequestValidator : AbstractValidator<GetMotorcycleMetadataTypeValuesByIdRequest>
{
    public GetMotorcycleMetadataTypeValuesByIdRequestValidator()
    {
        RuleFor(request => request.Id).NotEmpty().NotEqual(Guid.Empty);
    }
}