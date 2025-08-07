using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.GetById;

public class GetCategoriesByParentIdRequestValidator : AbstractValidator<GetCategoriesByParentIdRequest>
{
    public GetCategoriesByParentIdRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}