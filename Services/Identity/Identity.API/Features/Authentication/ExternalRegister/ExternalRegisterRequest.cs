using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Authentication.ExternalRegister;

public class ExternalRegisterRequest : LoggableRequest, IRequest<Response<ExternalRegisterResponse>>
{
    public string Provider { get; set; }
    public string IdToken { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PrivacyPolicyVersion { get; set; }
    public bool Agreement { get; set; }
    public bool? CommunicationPermission { get; set; }
}