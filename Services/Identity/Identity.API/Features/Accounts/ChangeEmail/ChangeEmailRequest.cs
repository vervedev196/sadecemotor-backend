using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ChangeEmail;

public class ChangeEmailRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string NewEmail { get; set; }
}