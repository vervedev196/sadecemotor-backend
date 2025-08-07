using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;

public class GetBusinessAccountsBySearchTermRequestValidator : AbstractValidator<GetBusinessAccountsBySearchTermRequest>
{
    public GetBusinessAccountsBySearchTermRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}