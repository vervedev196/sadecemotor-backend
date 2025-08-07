using ClassifiedAds.BackgroundJobs.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.Notification;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class CheckIYSConsentWorkerService(IBus bus) : IWorkerService
{
    public async Task Execute()
    {
        Console.WriteLine("CheckIYSConsentWorkerService started working.");

        await bus.Publish(new CheckExistingIysConsentsEvent());
        
        Console.WriteLine("CheckIYSConsentWorkerService ended working.");
    }
}