using MediatR;

namespace ClassifiedAds.API.Features.BrandPools.Approve;

public class ApproveBrandPoolRequest(Guid brandPoolId, string approvedBy) : IRequest
{
    public Guid BrandPoolId { get; } = brandPoolId;
    public string ApprovedBy { get; } = approvedBy;
}