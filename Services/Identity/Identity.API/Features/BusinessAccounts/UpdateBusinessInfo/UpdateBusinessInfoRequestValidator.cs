using FluentValidation;
using Identity.Data.Relational.Enums;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessInfo;

public class UpdateBusinessInfoRequestValidator : AbstractValidator<UpdateBusinessInfoRequest>
{
    public UpdateBusinessInfoRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.CommercialTitle).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Town).NotEmpty();
        RuleFor(x => x.TaxAdministration).NotEmpty();
        RuleFor(x => x.TaxNumber).NotEmpty().Length(10,11).When(w => w.Type == BusinessType.Other);
        RuleFor(x => x.IdentityNumber).NotEmpty().Length(11).When(w => w.Type == BusinessType.SoleProprietorship);
        RuleFor(x => x.LandPhone).NotEmpty().Matches(@"^(\+[0-9]{8,20})$");
        RuleFor(x => x.MersisNumber).NotEmpty();
        RuleFor(x => x.KepAddress).NotEmpty().EmailAddress();
        RuleFor(x => x.Address).NotEmpty().MinimumLength(10);
    }
}