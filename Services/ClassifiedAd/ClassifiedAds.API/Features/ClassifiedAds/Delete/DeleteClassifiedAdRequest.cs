using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAds.Delete;

public class DeleteClassifiedAdRequest(Guid id, string deletedBy) : LoggableRequest, IRequest
{
    public Guid Id { get; } = id;
    public string DeletedBy { get; } = deletedBy;
}