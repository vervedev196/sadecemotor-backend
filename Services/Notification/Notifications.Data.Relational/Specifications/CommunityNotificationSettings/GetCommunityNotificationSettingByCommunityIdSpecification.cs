using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.CommunityNotificationSettings;

public sealed class GetCommunityNotificationSettingByCommunityIdSpecification : BaseSpecification<CommunityNotificationSetting>
{
    public GetCommunityNotificationSettingByCommunityIdSpecification(Guid communityId, params string[] includes)
    {
        Criteria = setting => setting.CommunityId == communityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetCommunityNotificationSettingByCommunityIdSpecification(Guid accountId, Guid communityId, params string[] includes)
    {
        Criteria = setting => setting.AccountId == accountId &&
                              setting.CommunityId == communityId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}