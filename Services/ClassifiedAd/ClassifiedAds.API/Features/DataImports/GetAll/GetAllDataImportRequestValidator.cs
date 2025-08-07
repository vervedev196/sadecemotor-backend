using FluentValidation;

namespace ClassifiedAds.API.Features.DataImports.GetAll;

public class GetAllDataImportRequestValidator : AbstractValidator<GetAllDataImportRequest>
{
    public GetAllDataImportRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0).LessThan(100);
    }
}