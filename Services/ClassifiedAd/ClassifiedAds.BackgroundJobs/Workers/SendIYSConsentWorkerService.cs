using ClassifiedAds.BackgroundJobs.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.Notification;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class SendIYSConsentWorkerService(IBus bus) : IWorkerService
{
    public async Task Execute()
    {
        Console.WriteLine("SendIYSConsentWorkerService started working.");

        await bus.Publish(new SendWaitingIysConsentsEvent());
        
        Console.WriteLine("SendIYSConsentWorkerService ended working.");
    }
}