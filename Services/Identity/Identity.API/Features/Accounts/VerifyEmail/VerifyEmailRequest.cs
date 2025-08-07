using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.VerifyEmail;

public class VerifyEmailRequest : LoggableRequest, IRequest
{
    public string Token { get; set; }
}