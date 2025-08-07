using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Brands.Delete;

public class DeleteBrandRequest(Guid brandId, string deletedBy) : LoggableRequest, IRequest
{
    public Guid Id { get; } = brandId;
    public string DeletedBy { get; } = deletedBy;
}