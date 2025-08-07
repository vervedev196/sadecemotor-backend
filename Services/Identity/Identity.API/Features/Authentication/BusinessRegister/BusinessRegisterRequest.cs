using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Authentication.BusinessRegister;

public class BusinessRegisterRequest : LoggableRequest, IRequest<Response<BusinessRegisterResponse>>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public GenderType Gender { get; set; }
    public string BusinessName { get; set; }
    public string BusinessAddress { get; set; }
    public BusinessType BusinessType { get; set; }
    public string TaxAdministration { get; set; }
    public string TaxNumber { get; set; }
    public string IdentityNumber { get; set; }
    public bool Agreement { get; set; }
    public bool? CommunicationPermission { get; set; }
    public string? ReCaptchaToken { get; set; }
}