using FluentValidation;
using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Constants;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessAccount;

public class UpdateBusinessAccountRequestValidator : AbstractValidator<UpdateBusinessAccountRequest>
{
    public UpdateBusinessAccountRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2);
        RuleFor(x => x.Address).NotEmpty().MinimumLength(10);
        RuleFor(x => x.FirstName).NotEmpty().MinimumLength(2);
        RuleFor(x => x.LastName).NotEmpty().MinimumLength(2);
        RuleFor(x => x.UserName).NotEmpty().MinimumLength(2);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^(\+[0-9]{8,20})$").When(x => !(x.Role?.Contains(RoleNames.SuperAdmin) ?? false));
        RuleFor(x => x.LandPhone).NotEmpty().Matches(@"^(\+[0-9]{8,20})$").When(x => !(x.Role?.Contains(RoleNames.SuperAdmin) ?? false));
        RuleFor(x => x.TaxAdministration).NotEmpty();
        RuleFor(x => x.TaxNumber).NotEmpty().Length(10,11);
        RuleFor(x => x.IdentityNumber).NotEmpty().Length(11).When(w => w.Type == BusinessType.SoleProprietorship);
        RuleFor(x => x.MersisNumber).NotEmpty().Length(16).When(x => !(x.Role?.Contains(RoleNames.SuperAdmin) ?? false));
    }
}