using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ChangeName;

public class ChangeNameRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid AccountId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public GenderType Gender { get; set; }
}