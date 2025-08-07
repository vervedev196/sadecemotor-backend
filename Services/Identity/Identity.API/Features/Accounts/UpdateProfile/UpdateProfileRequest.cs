using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.UpdateProfile;

public class UpdateProfileRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public GenderType Gender { get; set; }
}