using FluentValidation;

namespace ClassifiedAds.API.Features.DataImports.Delete;

public class DeleteDataImportRequestValidator : AbstractValidator<DeleteDataImportRequest>
{
    public DeleteDataImportRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}