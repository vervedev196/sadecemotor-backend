using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandPools.GetByClassifiedAdId;

public class GetBrandPoolByClassifiedAdIdRequest(Guid listingId) : IRequest<Response<GetBrandPoolByClassifiedAdIdResponse>>
{
    public Guid ClassifiedAdId { get; set; } = listingId;
}