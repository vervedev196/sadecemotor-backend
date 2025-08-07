using AutoMapper;
using MediatR;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotifications;
using Notifications.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.AccountNotification.GetAll;

public class GetAllNotificationsRequestHandler(IAccountNotificationRepository accountNotificationRepository, IMapper mapper) : IRequestHandler<GetAllNotificationsRequest, PagedResponse<GetAllNotificationsResponse>>
{
    public async Task<PagedResponse<GetAllNotificationsResponse>> Handle(GetAllNotificationsRequest request, CancellationToken cancellationToken)
    {
        var notificationsSpecification = new GetAccountNotificationByAccountIdSpecification(request.AccountId, request.ModuleType, request.PageIndex - 1, request.PageSize);
        var notifications = accountNotificationRepository.GetAll(notificationsSpecification).ToList();
        var count = accountNotificationRepository.Count(notificationsSpecification);
        var result = mapper.Map<List<GetAllNotificationsResponse>>(notifications);
        
        notifications.ForEach(x =>
        {
            x.ChangeReadStatus(true);
            accountNotificationRepository.Update(x);
        });
        await accountNotificationRepository.SaveAsync(cancellationToken);
        
        var response = new PagedResponse<GetAllNotificationsResponse>(result, count, request.PageIndex, request.PageSize);
        return response;
    }
}