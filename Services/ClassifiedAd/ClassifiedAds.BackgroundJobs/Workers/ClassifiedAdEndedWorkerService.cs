using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class ClassifiedAdEndedWorkerService(IClassifiedAdRepository classifiedAdRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository) : IWorkerService
{
    public async Task Execute()
    {
        Console.WriteLine("ClassifiedAdEndedWorkerService started working.");

        var endedClassifiedAdsSpecification = new GetEndedActiveClassifiedAdsSpecification();
        var endedClassifiedAds = classifiedAdRepository.GetAll(endedClassifiedAdsSpecification);
        var reason = "İlan süresi doldu.";
        foreach (var classifiedAd in endedClassifiedAds)
        {
            classifiedAd.ChangeStatus(ClassifiedAdStatusType.Ended, reason, "System");
            classifiedAdRepository.Update(classifiedAd);

            var elasticClassifiedAd = elasticClassifiedAdRepository.GetById(classifiedAd.ClassifiedAdId);
            elasticClassifiedAd.Status = ElasticClassifiedAdStatusType.Ended;
            elasticClassifiedAd.Reason = reason;
            elasticClassifiedAdRepository.Update(elasticClassifiedAd);
        }

        await classifiedAdRepository.SaveAsync();
        Console.WriteLine("ClassifiedAdEndedWorkerService ended working.");
    }
}