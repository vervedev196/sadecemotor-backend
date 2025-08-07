using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Repositories;

public class NotificationCategoryRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, NotificationCategory>(dbContext), INotificationCategoryRepository;