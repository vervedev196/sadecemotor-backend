using MediatR;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotifications;

namespace Notifications.API.Features.AccountNotification.GetStats;

public class GetNotificationStatsRequestHandler(IAccountNotificationRepository accountNotificationRepository) : IRequestHandler<GetNotificationStatsRequest, GetNotificationStatsResponse>
{
    public Task<GetNotificationStatsResponse> Handle(GetNotificationStatsRequest request, CancellationToken cancellationToken)
    {
        var accountNotificationsSpecification = new GetUnreadAccountNotificationByAccountIdSpecification(request.AccountId, request.ModuleType);
        var hasListingUnreadNotification = accountNotificationRepository.Any(accountNotificationsSpecification);
        
        var response = new GetNotificationStatsResponse
        {
            HasListingUnreadNotification = hasListingUnreadNotification,
            HasUnreadNotification = hasListingUnreadNotification
        };
        
        return Task.FromResult(response);
    }
}