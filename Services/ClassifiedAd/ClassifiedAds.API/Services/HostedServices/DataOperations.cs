using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Services.HostedServices;

public class DataOperations(IServiceProvider serviceProvider) : BackgroundService
{
    ApplicationDbContext context;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            
            var category = context.Categories.Include(i => i.Brands).FirstOrDefault(x => x.CategoryId == Guid.Parse("5b0ffd63-29d9-4506-8bb5-63b403644b70"));
            var metadataTypes = context.MetadataTypes.Include(i => i.MetadataValues).Where(x => x.CategoryId == category.CategoryId).ToList();
            var metadataForms = context.MetadataForms.Where(x => x.CategoryId == category.CategoryId).ToList();

            var category2 = new Category("Ayakkabı", "", false, category.CategoryType, 2);
            var brands2 = category.Brands.Select(x => new Brand(Guid.NewGuid(), x.Name, "", null, "bulk", x.Name.GenerateSlug())).ToList();
            var i = 1;
            var metadataTypes2 = metadataTypes.Select(s => new MetadataType(category.CategoryId, s.Name, "")).ToList();
            var metadataForms2 = metadataForms.Select(s => new MetadataForm(Guid.NewGuid(), category.CategoryId, i++, s.Label, s.Placeholder, s.FormType, s.ControlType, s.MultipleSelection, s.Required, s.Filterable, s.CreatedBy)).ToList();
        }
    }
}