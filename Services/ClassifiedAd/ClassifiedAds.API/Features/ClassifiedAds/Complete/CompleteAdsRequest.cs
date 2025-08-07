using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.Complete;

public class CompleteAdsRequest(Guid classifiedAdId, CompleteRequestType requestType, string createdBy) : LoggableRequest, IRequest
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
    public CompleteRequestType RequestType { get; } = requestType;
    public string CreatedBy { get; } = createdBy;
}

public enum CompleteRequestType
{
    Create,
    Update
}