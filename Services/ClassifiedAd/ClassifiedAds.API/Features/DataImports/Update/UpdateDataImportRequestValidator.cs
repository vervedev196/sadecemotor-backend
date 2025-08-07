using FluentValidation;

namespace ClassifiedAds.API.Features.DataImports.Update;

public class UpdateDataImportRequestValidator : AbstractValidator<UpdateDataImportRequest>
{
    public UpdateDataImportRequestValidator()
    {
    }
}