using FluentValidation;

namespace Identity.API.Features.Authentication.RequestCode;

public class RequestCodeRequestValidator : AbstractValidator<RequestCodeRequest>
{
    public RequestCodeRequestValidator()
    {
        RuleFor(request => request.PhoneNumber).NotEmpty().NotNull();
    }
}