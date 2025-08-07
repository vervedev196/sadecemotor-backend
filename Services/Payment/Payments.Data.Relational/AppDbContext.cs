using Microsoft.EntityFrameworkCore;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.Models;

namespace Payments.Data.Relational;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Payment> Payments { get; set; }
    public DbSet<OutgoingRequestLog> OutgoingRequestLogs { get; set; }
    public DbSet<AytemizPayment> AytemizPayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}