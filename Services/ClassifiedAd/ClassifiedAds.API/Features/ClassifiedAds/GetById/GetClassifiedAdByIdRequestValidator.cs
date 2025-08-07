using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetById;

public class GetClassifiedAdByIdRequestValidator : AbstractValidator<GetClassifiedAdByIdRequest>
{
    public GetClassifiedAdByIdRequestValidator()
    {
        RuleFor(p => p.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}