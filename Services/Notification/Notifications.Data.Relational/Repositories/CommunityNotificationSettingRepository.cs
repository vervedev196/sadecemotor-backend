using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class CommunityNotificationSettingRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, CommunityNotificationSetting>(dbContext), ICommunityNotificationSettingRepository
{
}