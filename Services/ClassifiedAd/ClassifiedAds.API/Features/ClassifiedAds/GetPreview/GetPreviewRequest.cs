using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetPreview;

public class GetPreviewRequest(Guid classifiedAdId) : IRequest<Response<GetPreviewResponse>>
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
}