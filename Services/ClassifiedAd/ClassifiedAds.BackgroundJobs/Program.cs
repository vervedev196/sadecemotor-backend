using ClassifiedAds.BackgroundJobs;
using ClassifiedAds.BackgroundJobs.Extensions;
using ClassifiedAds.BackgroundJobs.Workers;
using Hangfire;
using Microsoft.FeatureManagement;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDatabase(builder.Configuration)
    .AddDefaultServices(builder.Configuration)
    .SetConstants(builder.Configuration)
    .AddControllersWithViews();
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseInMemoryStorage());

builder.Services.AddHangfireServer();
builder.Services.AddEventBus(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    DashboardTitle = "TigersApp",
    DarkModeEnabled = true,
    Authorization = new[]
    {
        new HangfireDashboardAuthenticationFilter(new HangfireDashboardAuthenticationFilterConfiguration
        {
            Users = new[]
            {
                new HangfireDashboardAuthenticationUser
                {
                    Username = "sadecemotor",
                    Password = "SM-2024"
                }
            }
        })
    }
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHangfireDashboard();

#if !DEBUG
var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();
var featureManagement = app.Services.GetRequiredService<IFeatureManager>();
//Quick Run Example. = BackgroundJob.Enqueue<MenuPreparerWorkerService>(s => s.Execute());
//BackgroundJob.Enqueue<MenuPreparerWorkerService>(s => s.Execute());
//BackgroundJob.Enqueue<ClassifiedAdEditPendingReviewChecker>(s => s.Execute());

var isPendingServicesEnabled = featureManagement.IsEnabledAsync("EnablePendingClassifiedAdCheck").Result;
var isIYSServiceEnabled = featureManagement.IsEnabledAsync("EnableIYSService").Result;


if (isPendingServicesEnabled)
{
    recurringJobManager.AddOrUpdate<ClassifiedAdPendingReviewCheckerWorkerService>("ClassifiedAdPendingReviewChecker",
        s => s.Execute(), "0/30 * * * *", new RecurringJobOptions()
        {
            MisfireHandling = MisfireHandlingMode.Relaxed
        });

    recurringJobManager.AddOrUpdate<ClassifiedAdEditPendingReviewCheckerWorkerService>(
        "ClassifiedAdEditPendingReviewChecker", s => s.Execute(), "0 */2 * * *", new RecurringJobOptions()
        {
            MisfireHandling = MisfireHandlingMode.Relaxed
        });
}

recurringJobManager.AddOrUpdate<FeedLastClassifiedAdDate>("FeedLastClassifiedAdDate", s => s.Execute(), "40 */1 * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});
                                                       
recurringJobManager.AddOrUpdate<MenuPreparerWorkerService>("MenuPreparerWorkerService", s => s.Execute(), "20 */1 * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});

recurringJobManager.AddOrUpdate<CompatibleBrandSyncWorkerService>("CompatibleBrandSyncWorker", s => s.Execute(), "0 */3 * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});

recurringJobManager.AddOrUpdate<DataImportWorkerService>("DataImportWorker", s => s.Execute(), "*/5 * * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});

recurringJobManager.AddOrUpdate<ClassifiedAdEndedWorkerService>("ClassifiedAdEnded", s => s.Execute(), "*/1 * * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});

recurringJobManager.AddOrUpdate<CheckClassifiedAdExpirationWorkerService>("CheckClassifiedAdExpiration", s => s.Execute(), "0 15 * * *", new RecurringJobOptions()
{
    MisfireHandling = MisfireHandlingMode.Relaxed
});

if(isIYSServiceEnabled)
{
    recurringJobManager.AddOrUpdate<SendIYSConsentWorkerService>("SendIYSConsent", s => s.Execute(), "0 23 * * *", new RecurringJobOptions
    {
        MisfireHandling = MisfireHandlingMode.Relaxed
    });

    recurringJobManager.AddOrUpdate<CheckIYSConsentWorkerService>("CheckIYSConsent", s => s.Execute(), "0 22 * * *", new RecurringJobOptions
    {
        MisfireHandling = MisfireHandlingMode.Relaxed
    });

}
#endif
app.Run();