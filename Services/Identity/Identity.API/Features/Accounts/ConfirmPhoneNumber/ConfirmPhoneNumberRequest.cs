using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ConfirmPhoneNumber;

public class ConfirmPhoneNumberRequest() : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string PhoneNumber { get; set; }
    public string Code { get; set; }
}