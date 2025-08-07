using FluentValidation;

namespace Content.API.Features.Seos.GetByTypeAndSlug;

public class GetSeoDataByTypeAndSlugRequestValidator : AbstractValidator<GetSeoDataByTypeAndSlugRequest>
{
    public GetSeoDataByTypeAndSlugRequestValidator()
    {
        RuleFor(p => p.DataType).IsInEnum();
    }
}