using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.ClassifiedAdNotificationSettings;

public class GetClassifiedAdNotificationSettingByClassifiedAdSpecification : BaseSpecification<ClassifiedAdNotificationSetting>
{
    public GetClassifiedAdNotificationSettingByClassifiedAdSpecification(Guid accountId, Guid classifiedAdId)
    {
        Criteria = x => x.AccountId == accountId && x.ClassifiedAdId == classifiedAdId;
    }
}

public class
    GetActiveClassifiedAdNotificationSettingByClassifiedAdSpecification : BaseSpecification<
    ClassifiedAdNotificationSetting>
{
    public GetActiveClassifiedAdNotificationSettingByClassifiedAdSpecification(List<Guid> classifiedAdId)
    {
        Criteria = x => classifiedAdId.Contains(x.ClassifiedAdId) && x.IsEnabled && (x.EmailNotification || x.PushNotification);
    }
    
    public GetActiveClassifiedAdNotificationSettingByClassifiedAdSpecification(Guid classifiedAdId)
    {
        Criteria = x => x.ClassifiedAdId == classifiedAdId && x.IsEnabled && (x.EmailNotification || x.PushNotification);
    }
}