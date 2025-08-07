using FluentValidation;

namespace Marketplace.API.Features.Aytemiz.GetCounties;

public class GetCountiesByCityCodeRequestValidator : AbstractValidator<GetCountiesByCityCodeRequest>
{
    public GetCountiesByCityCodeRequestValidator()
    {
        RuleFor(x => x.CityCode).NotEmpty().NotEqual(string.Empty);
    }
}