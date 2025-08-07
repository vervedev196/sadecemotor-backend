using MediatR;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Delete;

public class DeleteClassifiedAdAcceleratePackageRequest(Guid classifiedAdId, Guid acceleratePackagePriceId) : IRequest
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
    public Guid Id { get; } = acceleratePackagePriceId;
}