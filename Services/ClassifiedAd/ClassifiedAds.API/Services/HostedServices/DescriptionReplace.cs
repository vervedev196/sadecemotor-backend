using System.Text;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClassifiedAds.API.Services.HostedServices;

public class DescriptionReplace(IServiceProvider serviceProvider) : BackgroundService
{
    ApplicationDbContext context;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            while (true)
            {
                var classifiedAds = await context.ClassifiedAds.Where(w => w.Description.Contains("sahibinden.com")).OrderBy(o => o.ClassifiedAdId).Take(100).ToListAsync(stoppingToken);

                if (!classifiedAds.Any())
                {
                    break;
                }
                
                foreach (var ad in classifiedAds)
                {
                    string searchText = "sahibinden.com";
                    string descriptionLower = ad.Description.ToLower();
                    string description = ad.Description;

                    if (descriptionLower.Contains(searchText))
                    {
                        int index = 0;

                        while ((index = descriptionLower.IndexOf(searchText, index)) != -1)
                        {
                            var dStartSubString = descriptionLower.Substring(0, index);
                            var dStartIndex = dStartSubString.LastIndexOf("http");
                            var dEndSubString = descriptionLower.Substring(index);
                            var dEndIndex = dEndSubString.IndexOf("com") + 2;
                        
                            var getLink = descriptionLower.Substring(dStartIndex,  (index - dStartIndex) + dEndIndex);
                            
                            descriptionLower = descriptionLower.Remove(dStartIndex, getLink.Length + 1);
                            description = description.Remove(dStartIndex, getLink.Length + 1);
                            //stringBuilder.Insert(index, new string(' ', searchText.Length));
                            index = 0;
                        }

                        description = description.Replace("https://www.sahibinden.com", "");
                        description = description.Replace("www.sahibinden.com", "");
                        description = description.Replace("sahibinden.com", "");
                        ad.UpdateDescription(description);
                    }
                }

                await context.SaveChangesAsync(stoppingToken);
            }
        }
    }
}