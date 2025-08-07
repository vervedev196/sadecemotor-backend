using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class AccountNotificationPermissionRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, AccountNotificationPermission>(dbContext), IAccountNotificationPermissionRepository;