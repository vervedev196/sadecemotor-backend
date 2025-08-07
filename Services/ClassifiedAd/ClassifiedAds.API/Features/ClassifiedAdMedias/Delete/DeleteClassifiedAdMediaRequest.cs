using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Delete;

public class DeleteClassifiedAdMediaRequest(Guid classifiedAdMediaId, string deletedBy, string createdBy, Guid listingId) : LoggableRequest, IRequest
{
    public Guid Id { get; } = classifiedAdMediaId; 
    public string DeletedBy { get; } = deletedBy;
    public string CreatedBy { get; } = createdBy;
    public Guid ListingId { get; } = listingId;
}