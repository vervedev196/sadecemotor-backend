using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Search;

public class ClassifiedAdEditSearchRequestValidator : AbstractValidator<ClassifiedAdEditSearchRequest>
{
    public ClassifiedAdEditSearchRequestValidator()
    {
        RuleFor(request => request.ChangeStatusType).IsInEnum();
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}