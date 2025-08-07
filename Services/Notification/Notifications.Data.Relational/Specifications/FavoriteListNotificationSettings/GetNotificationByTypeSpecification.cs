using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Specifications.FavoriteListNotificationSettings;

public sealed class GetFavoriteListClassifiedAdByTypeSpecification : BaseSpecification<FavoriteListClassifiedAd>
{
    public GetFavoriteListClassifiedAdByTypeSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = s => s.ClassifiedAdId == classifiedAdId && (s.FavoriteListNotificationSetting.PushNotification || s.FavoriteListNotificationSetting.EmailNotification);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}