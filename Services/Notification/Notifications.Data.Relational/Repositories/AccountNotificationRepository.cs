using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class AccountNotificationRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, AccountNotification>(dbContext), IAccountNotificationRepository
{
}