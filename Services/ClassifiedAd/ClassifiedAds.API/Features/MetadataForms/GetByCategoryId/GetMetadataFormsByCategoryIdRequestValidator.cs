using FluentValidation;

namespace ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;

public class GetMetadataFormsByCategoryIdRequestValidator : AbstractValidator<GetMetadataFormsByCategoryIdRequest>
{
    public GetMetadataFormsByCategoryIdRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
    }
}