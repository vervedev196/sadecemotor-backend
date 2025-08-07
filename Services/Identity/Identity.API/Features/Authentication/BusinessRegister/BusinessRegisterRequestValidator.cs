using FluentValidation;
using Identity.Data.Relational.Enums;

namespace Identity.API.Features.Authentication.BusinessRegister;

public class BusinessRegisterRequestValidator : AbstractValidator<BusinessRegisterRequest>
{
    public BusinessRegisterRequestValidator()
    {
        RuleFor(request => request.FirstName).NotEmpty().MinimumLength(2);
        RuleFor(request => request.LastName).NotEmpty().MinimumLength(2);
        RuleFor(request => request.Email).EmailAddress();
        RuleFor(request => request.Phone).NotEmpty().Matches(@"^(\+[0-9]{8,20})$");
        RuleFor(request => request.BusinessName).NotEmpty().MinimumLength(2);
        RuleFor(request => request.BusinessAddress).NotEmpty();
        RuleFor(request => request.BusinessType).IsInEnum();
        RuleFor(request => request.TaxAdministration).NotEmpty();
        RuleFor(request => request.TaxNumber).NotEmpty().Length(10,11).When(w => w.BusinessType == BusinessType.Other);
        RuleFor(request => request.IdentityNumber).NotEmpty().Length(11).When(w => w.BusinessType == BusinessType.SoleProprietorship);
        RuleFor(request => request.Agreement).Must(x => x);
    }
}