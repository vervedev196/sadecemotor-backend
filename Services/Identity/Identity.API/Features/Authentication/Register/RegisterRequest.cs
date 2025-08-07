using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Authentication.Register;

public class RegisterRequest : LoggableRequest, IRequest<Response<RegisterResponse>>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public GenderType Gender { get; set; }
    public bool Agreement { get; set; }
    public bool? CommunicationPermission { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? ReCaptchaToken { get; set; }
}