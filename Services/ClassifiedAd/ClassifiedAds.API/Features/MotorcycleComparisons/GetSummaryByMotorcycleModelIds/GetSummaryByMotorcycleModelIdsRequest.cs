using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;

public class GetSummaryByMotorcycleModelIdsRequest(List<Guid> motorcycleModelIds, Guid accountId, string createdBy) : IRequest<Response<GetSummaryByMotorcycleModelIdsResponse>>
{
    public List<Guid> MotorcycleModelIds { get; } = motorcycleModelIds;
    public Guid AccountId { get; } = accountId;
    public string CreatedBy { get; } = createdBy;
}