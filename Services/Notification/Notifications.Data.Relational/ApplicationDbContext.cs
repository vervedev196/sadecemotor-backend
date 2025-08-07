using MediatR;
using Notifications.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Extensions;

namespace Notifications.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IPublisher publisher) : DbContext(options)
{
    public DbSet<Account> Accounts { get; set; }
    public DbSet<AccountNotification> AccountNotifications { get; set; }
    public DbSet<AccountNotificationPermission> AccountNotificationPermissions { get; set; }
    public DbSet<ClassifiedAdNotificationSetting> ClassifiedAdNotificationSettings { set; get; }
    public DbSet<CommunityNotificationSetting> CommunityNotificationSettings { get; set; }
    public DbSet<Notification> NotificationPermissions { set; get; }
    public DbSet<NotificationCategory> NotificationCategories { get; set; }
    public DbSet<CommunicationPermission> CommunicationPermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        if (result > 0)
        {
            await publisher.DispatchDomainEvents(this);
        }

        return result;
    }
}