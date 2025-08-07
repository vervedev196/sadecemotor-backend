using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Compare;

public class CompareMotorcyclesRequest(List<Guid> motorcycleIds, List<string> motorcycleSlugs, Guid accountId, string createdBy) : IRequest<Response<CompareMotorcyclesResponse>>
{
    public List<Guid>? MotorcycleIds { get; } = motorcycleIds;
    public List<string>? MotorcycleSlugs { get; } = motorcycleSlugs;
    public Guid AccountId { get; } = accountId;
    public string CreatedBy { get; } = createdBy;
}