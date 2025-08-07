using Identity.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessInfo;

public class UpdateBusinessInfoRequest : LoggableRequest, IRequest
{
    internal Guid AccountId { get; set; }
    public BusinessType Type { get; set; }

    public string CommercialTitle { get; set; }
    public Guid City { get; set; }
    public Guid Town { get; set; }

    public string TaxAdministration { get; set; }
    public string TaxNumber { get; set; }
    public string IdentityNumber { get; set; }

    public string LandPhone { get; set; }
    public string MersisNumber { get; set; }
    public string KepAddress { get; set; }

    public IFormFile? TaxCertificateFile { get; set; }
    public IFormFile? AuthorizedSignaturesFile { get; set; }
    public IFormFile? ComplianceCertificateFile { get; set; }
    public string Address { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}