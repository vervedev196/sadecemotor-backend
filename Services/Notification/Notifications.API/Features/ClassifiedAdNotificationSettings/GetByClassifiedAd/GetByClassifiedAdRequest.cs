using MediatR;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;

public class GetByClassifiedAdRequest(Guid accountId, Guid classifiedAdId) : IRequest<Response<GetByClassifiedAdResponse>>
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
    public Guid AccountId { get; } = accountId;
}