using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;

public class GetClassifiedAdComplatinsByClassifiedAdIdRequestValidator : AbstractValidator<GetClassifiedAdComplatinsByClassifiedAdIdRequest>
{
    public GetClassifiedAdComplatinsByClassifiedAdIdRequestValidator()
    {
        RuleFor(p => p.ClassifiedAdId).NotEqual(Guid.Empty);
        RuleFor(p => p.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(p => p.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}