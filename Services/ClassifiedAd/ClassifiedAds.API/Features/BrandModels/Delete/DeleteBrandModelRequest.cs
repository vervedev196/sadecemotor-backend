using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.BrandModels.Delete;

public class DeleteBrandModelRequest(Guid brandId, string deletedBy) : LoggableRequest, IRequest
{
    public Guid Id { get; } = brandId;
    public string DeletedBy { get; } = deletedBy;
}