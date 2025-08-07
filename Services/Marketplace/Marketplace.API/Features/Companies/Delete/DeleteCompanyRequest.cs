using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Marketplace.API.Features.Companies.Delete;

public class DeleteCompanyRequest(Guid companyId, string deletedBy) : LoggableRequest, IRequest
{
    public Guid CompanyId { get; } = companyId;
    [JsonIgnore] internal string DeletedBy { get; } = deletedBy;
}