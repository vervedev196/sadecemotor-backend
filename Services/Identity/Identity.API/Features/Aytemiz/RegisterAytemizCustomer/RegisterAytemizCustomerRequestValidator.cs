using FluentValidation;

namespace Identity.API.Features.Aytemiz.RegisterAytemizCustomer;

public class RegisterAytemizCustomerRequestValidator : AbstractValidator<RegisterAytemizCustomerRequest>
{
    public RegisterAytemizCustomerRequestValidator()
    {
        RuleFor(p => p.AccountId).NotEqual(Guid.Empty).NotNull();
        RuleFor(p => p.FirstName).NotEmpty().NotNull();
        RuleFor(p => p.LastName).NotEmpty().NotNull();
        RuleFor(p => p.MobileNumber).NotEmpty().NotNull();
        RuleFor(p => p.PlateNumber).NotEmpty().NotNull();
        RuleFor(p => p.Email).NotEmpty().NotNull();
        RuleFor(p => p.AgreementApproval).NotEmpty().NotNull();
        RuleFor(p => p.GovernmentId).NotEmpty().NotNull();
        RuleFor(p => p.CityCode).NotEmpty().NotNull();
        RuleFor(p => p.CountyCode).NotEmpty().NotNull();
    }
}