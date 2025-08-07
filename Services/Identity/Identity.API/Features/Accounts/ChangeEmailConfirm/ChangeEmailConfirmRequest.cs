using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ChangeEmailConfirmConfirm;

public class ChangeEmailConfirmRequest : LoggableRequest, IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public string NewEmail { get; set; }
    public string OtpCode { get; set; }
}