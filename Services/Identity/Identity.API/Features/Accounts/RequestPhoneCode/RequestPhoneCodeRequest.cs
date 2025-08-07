using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.RequestPhoneCode;

public class RequestPhoneCodeRequest() : LoggableRequest, IRequest<Response<RequestPhoneCodeResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string PhoneNumber { get; set; }
}