using FluentValidation;

namespace Identity.API.Features.Accounts.GetProfileById;

public class GetProfileByIdRequestValidator : AbstractValidator<GetProfileByIdRequest>
{
    public GetProfileByIdRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}