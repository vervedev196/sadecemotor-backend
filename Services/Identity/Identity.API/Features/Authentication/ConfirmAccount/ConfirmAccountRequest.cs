using MediatR;

namespace Identity.API.Features.Authentication.ConfirmAccount;

public class ConfirmAccountRequest(string email, string code) : IRequest
{
    public string Email { get; } = email;
    public string Code { get; } = code;
}