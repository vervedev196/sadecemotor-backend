using FluentValidation;

namespace Identity.API.Features.Accounts.GetAll;

public class GetAllAccountsRequestValidator : AbstractValidator<GetAllAccountsRequest>
{
    public GetAllAccountsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}