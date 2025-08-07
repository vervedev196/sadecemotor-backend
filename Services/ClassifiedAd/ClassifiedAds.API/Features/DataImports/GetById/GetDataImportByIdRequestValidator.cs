using FluentValidation;

namespace ClassifiedAds.API.Features.DataImports.GetById;

public class GetDataImportByIdRequestValidator : AbstractValidator<GetDataImportByIdRequest>
{
    public GetDataImportByIdRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty);
    }
}