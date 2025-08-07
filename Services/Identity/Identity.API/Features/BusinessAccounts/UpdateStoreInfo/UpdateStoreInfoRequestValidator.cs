using FluentValidation;

namespace Identity.API.Features.BusinessAccounts.UpdateStoreInfo;

public class UpdateStoreInfoRequestValidator : AbstractValidator<UpdateStoreInfoRequest>
{
    public UpdateStoreInfoRequestValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.StoreName).NotEmpty().MinimumLength(2);
        RuleFor(x => x.StoreDescription).NotEmpty();
    }
}