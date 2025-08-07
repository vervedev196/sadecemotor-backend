using FluentValidation;

namespace ClassifiedAds.API.Features.DataImports.Create;

public class CreateDataImportRequestValidator : AbstractValidator<CreateDataImportRequest>
{
    public CreateDataImportRequestValidator()
    {
        RuleFor(request => request.File).NotNull();
        RuleFor(request => request.Type).IsInEnum();
    }
}