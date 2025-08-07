using FluentValidation;

namespace Payments.API.Features.Payments.CreateUrl;

public class CreateUrlRequestValidator : AbstractValidator<CreateUrlRequest>
{
    public CreateUrlRequestValidator()
    {
        RuleFor(request => request.FullName).NotEmpty();
        RuleFor(request => request.CardNumber).NotEmpty();
        RuleFor(request => request.ExpMonth).NotEmpty();
        RuleFor(request => request.ExpYear).NotEmpty();
        RuleFor(request => request.Cvc).NotEmpty();
        RuleFor(request => request.ReturnUrl).NotEmpty();
        RuleFor(request => request.TransactionType).IsInEnum();
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.ItemId).NotEqual(Guid.Empty).NotNull();
    }
}