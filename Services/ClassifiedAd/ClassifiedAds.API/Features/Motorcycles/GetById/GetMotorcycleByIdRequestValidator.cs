using FluentValidation;

namespace ClassifiedAds.API.Features.Motorcycles.GetById;

public class GetMotorcycleByIdRequestValidator : AbstractValidator<GetMotorcycleByIdRequest>
{
    public GetMotorcycleByIdRequestValidator()
    {
        RuleFor(request => request.MotorcycleId).NotEqual(Guid.Empty);
    }
}