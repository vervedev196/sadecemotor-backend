using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.UpdateAccount;

public class UpdateAccountRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public string ModifiedBy { get; set; }
    [JsonIgnore] public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public GenderType Gender { get; set; }
}