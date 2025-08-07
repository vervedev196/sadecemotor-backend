using AutoMapper;
using MediatR;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotifications;
using Notifications.Data.Relational.ValueObjects;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.AccountNotification.GetAllByGrouping;

public class GetAllByGroupingNotificationsRequestHandler(IAccountNotificationRepository accountNotificationRepository, IMapper mapper) : IRequestHandler<GetAllByGroupingNotificationsRequest, PagedResponse<GetAllByGroupingNotificationsResponse>>
{
    public async Task<PagedResponse<GetAllByGroupingNotificationsResponse>> Handle(GetAllByGroupingNotificationsRequest request, CancellationToken cancellationToken)
    {
        var notificationsSpecification = new GetAccountNotificationByAccountIdSpecification(request.AccountId, request.ModuleType, request.PageIndex - 1, request.PageSize);
        var notifications = accountNotificationRepository.GetAll(notificationsSpecification).ToList();
        var count = accountNotificationRepository.Count(notificationsSpecification);
        
        var result = notifications.GroupBy(g => g.SentDate.Value.Date).Select(s => new GetAllByGroupingNotificationsResponse
        {
            Date = s.Key,
            Notifications = mapper.Map<List<GetAllByGroupingNotificationsDatum>>(s.ToList())
        }).OrderByDescending(o => o.Date).ToList();
        
        notifications.ForEach(x =>
        {
            x.ChangeReadStatus(true);
            accountNotificationRepository.Update(x);
        });
        await accountNotificationRepository.SaveAsync(cancellationToken);
        
        var response = new PagedResponse<GetAllByGroupingNotificationsResponse>(result, count, request.PageIndex, request.PageSize);
        return response;
    }
}