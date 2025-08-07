using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.Companies.Update;

public class UpdateCompanyRequestValidator : AbstractValidator<UpdateCompanyRequest>
{
    public UpdateCompanyRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100);
        RuleFor(request => request.Address).MaximumLength(250);
        RuleFor(request => request.Latitude).GreaterThanOrEqualTo(-90).LessThanOrEqualTo(90).When(request => request.Latitude.HasValue);
        RuleFor(request => request.Longitude).GreaterThanOrEqualTo(-180).LessThanOrEqualTo(180).When(request => request.Longitude.HasValue);
        RuleFor(request => request.CityId).NotEqual(Guid.Empty);
        RuleFor(request => request.TownId).NotEqual(Guid.Empty);
        RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
    }
}