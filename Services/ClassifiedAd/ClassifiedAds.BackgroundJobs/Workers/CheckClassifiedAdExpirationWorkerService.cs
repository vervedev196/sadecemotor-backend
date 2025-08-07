using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class CheckClassifiedAdExpirationWorkerService(IClassifiedAdRepository classifiedAdRepository, IBus bus) : IWorkerService
{
    public async Task Execute()
    {
        Console.WriteLine("ClassifiedAdEndedWorkerService started working.");

        var endedClassifiedAdsSpecification = new GetClassifiedAdsByEndingInDaysSpecification(3);
        var endedClassifiedAds = classifiedAdRepository.GetAll(endedClassifiedAdsSpecification);

        foreach (var classifiedAd in endedClassifiedAds)
        {
            await bus.Publish(new ClassifiedAdExpiresEvent(NotificationType.ClassifiedAdPublicationExpiring,
                classifiedAd.ClassifiedAdId, classifiedAd.CustomerId));

        }
        
        Console.WriteLine("ClassifiedAdEndedWorkerService ended working.");
    }
}