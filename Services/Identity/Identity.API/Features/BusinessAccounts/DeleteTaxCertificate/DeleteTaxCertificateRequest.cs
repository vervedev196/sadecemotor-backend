using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.DeleteTaxCertificate;

public class DeleteTaxCertificateRequest(Guid accountId, string modifiedBy) : LoggableRequest, IRequest
{
    public Guid AccountId { get; set; } = accountId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}