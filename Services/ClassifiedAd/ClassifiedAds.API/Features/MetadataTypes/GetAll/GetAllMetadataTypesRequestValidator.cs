using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataTypes.GetAll;

public class GetAllMetadataTypesRequestValidator : AbstractValidator<GetAllMetadataTypesRequest>
{
    public GetAllMetadataTypesRequestValidator()
    {
    }
}