using System.Reflection;
using Identity.Data.Relational.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.Models;

namespace Identity.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContextOptions) : IdentityDbContext<Account, Role, Guid>(dbContextOptions)
{
    public DbSet<Account> Accounts { get; set; }
    public DbSet<AccountNotificationPermission> AccountNotificationPermissions { get; set; }
    public DbSet<AccountPackage> AccountPackages { get; set; }
    public DbSet<AccountPackageFeature> AccountPackageFeatures { get; set; }
    public DbSet<AccountPackageFeatureUsage> AccountPackageFeatureUsages { get; set; }
    public DbSet<AppVersion> AppVersions { get; set; }
    public DbSet<BusinessAccount> BusinessAccounts { get; set; }
    public DbSet<NotificationCategory> NotificationCategories { get; set; }
    public DbSet<NotificationPermission> NotificationPermissions { set; get; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<PackageFeature> PackagesFeatures { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<NotAllowedUserName> NotAllowedUserNames { get; set; }
    public DbSet<Claim> Claims { get; set; }
    public DbSet<AccountLog> AccountLogs { get; set; }
    public DbSet<AccountAttributes> AccountAttributes { get; set; }
    
    public DbSet<OutgoingRequestLog> OutgoingLogs { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<Account>().ToTable("accounts");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("account_claims");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("account_roles");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("account_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("account_tokens");
        
        builder.Entity<Role>().ToTable("roles");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");
        
        builder.Entity<AccountLog>().ToTable("account_logs");
        
        builder.Entity<AccountAttributes>().ToTable("account_attributes");
        builder.Entity<OutgoingRequestLog>().ToTable("outgoing_request_logs");

        
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}