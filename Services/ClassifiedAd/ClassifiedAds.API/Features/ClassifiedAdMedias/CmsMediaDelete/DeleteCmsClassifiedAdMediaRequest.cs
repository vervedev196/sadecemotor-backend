using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaDelete;

public class DeleteCmsClassifiedAdMediaRequest(Guid classifiedAdMediaId, string deletedBy, string createdBy) : LoggableRequest, IRequest
{
    public Guid Id { get; } = classifiedAdMediaId; 
    public string DeletedBy { get; } = deletedBy;
}