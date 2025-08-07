using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Authentication.RequestCode;

public class RequestCodeRequest(string phoneNumber, AccountType? accountType) : LoggableRequest, IRequest<Response<RequestCodeResponse>>
{
    public string PhoneNumber { get; } = phoneNumber;
    public AccountType? AccountType { get; } = accountType;
    public string? ReCaptchaToken { get; set; }
}