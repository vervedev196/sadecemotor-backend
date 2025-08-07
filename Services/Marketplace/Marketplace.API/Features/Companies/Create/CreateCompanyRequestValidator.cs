using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.Companies.Create;

public class CreateCompanyRequestValidator : AbstractValidator<CreateCompanyRequest>
{
    public CreateCompanyRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(100).WithMessage("İsim 100 karakterden uzun olamaz");
        RuleFor(request => request.Address).MaximumLength(250).When(request => !string.IsNullOrEmpty(request.Address)).WithMessage("Adres 250 karakterden uzun olamaz");
        RuleFor(request => request.Latitude).GreaterThanOrEqualTo(-90).LessThanOrEqualTo(90).When(request => request.Latitude.HasValue).WithMessage("Enlem değeri -90 ile 90 arasında olmalıdır.");
        RuleFor(request => request.Longitude).GreaterThanOrEqualTo(-180).LessThanOrEqualTo(180).When(request => request.Longitude.HasValue).WithMessage("Boylam değeri -180 ile 180 arasında olmalıdır.");
        RuleFor(request => request.CityId).NotEqual(Guid.Empty).When(request => request.CityId.HasValue).WithMessage("İl boş bırakılamaz");
        RuleFor(request => request.TownId).NotEqual(Guid.Empty).When(request => request.TownId.HasValue).WithMessage("İlçe boş bırakılamaz");
        RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
    }
}