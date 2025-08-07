using System.Reflection;
using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Content.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContextOptions) : DbContext(dbContextOptions)
{
    public DbSet<BlogCategory> BlogCategories { get; set; }
    public DbSet<BlogContent> BlogContents { get; set; }
    public DbSet<BlogContentReaction> BlogContentReactions { get; set; }
    public DbSet<Certificate> Certificates { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}