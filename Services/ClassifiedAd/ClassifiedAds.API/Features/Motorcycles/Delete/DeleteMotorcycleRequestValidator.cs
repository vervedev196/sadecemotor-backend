using FluentValidation;

namespace ClassifiedAds.API.Features.Motorcycles.Delete;

public class DeleteMotorcycleRequestValidator : AbstractValidator<DeleteMotorcycleRequest>
{
    public DeleteMotorcycleRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}