using FluentValidation;

namespace Content.API.Features.Persons.GetAll;

public class GetAllPersonsRequestValidator : AbstractValidator<GetAllPersonsRequest>
{
    public GetAllPersonsRequestValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThan(0);
        RuleFor(x => x.PageSize).GreaterThan(0).LessThan(100);
    }
}