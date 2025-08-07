using LinqKit;
using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.Notifications;

public sealed class GetNotificationsSpecification : BaseSpecification<Notification>
{
    public GetNotificationsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Notification>(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}