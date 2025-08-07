using MediatR;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Extensions;
using SadeceMotor.Shared.Models;

namespace Marketplace.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IPublisher publisher) : DbContext(options)
{
    public DbSet<OpportunityCategory> OpportunityCategories { get; set; }
    public DbSet<OpportunityCategoryCampaign> OpportunityCategoryCampaigns { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Town> Towns { get; set; }
    
    public DbSet<OutgoingRequestLog> OutgoingLogs { get; set; }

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


