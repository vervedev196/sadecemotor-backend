using FluentValidation;

namespace Identity.API.Features.Accounts.Search;

public class SearchAccountsRequestValidator : AbstractValidator<SearchAccountsRequest>
{
    public SearchAccountsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}