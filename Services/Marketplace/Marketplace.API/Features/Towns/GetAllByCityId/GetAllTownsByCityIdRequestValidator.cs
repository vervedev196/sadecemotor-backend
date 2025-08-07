using FluentValidation;

namespace Marketplace.API.Features.Towns.GetAllByCityId;

public class GetAllTownsByCityIdRequestValidator : AbstractValidator<GetAllTownsByCityIdRequest>
{
    public GetAllTownsByCityIdRequestValidator()
    {
        RuleFor(request => request.CityId).NotEqual(Guid.Empty);
    }
}