using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.MetadataValues;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class CompatibleBrandSyncWorkerService(
    IBrandRepository brandRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IMetadataValueRepository metadataValueRepository, ILogger<CompatibleBrandSyncWorkerService> logger) : IWorkerService
{
    public async Task Execute()
    {
        var brandsSpecification = new GetBrandsByCategoryTypeSpecification(CategoryType.Motorcycle);
        var brands = brandRepository.GetAll(brandsSpecification).ToList();
        var brandNames = brands.Select(s => s.Name).ToList();
        
        var metadataConfigSpecification =
            new GetMetadataTypeConfigsByConstantTypeSpecification(MetadataConstantType.CompatibleBrand, "MetadataType",
                "MetadataType.MetadataValues");
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataConfigSpecification).ToList();

        foreach (var config in metadataTypeConfigs)
        {
            var values = config.MetadataType.MetadataValues.Select(s => s.Value).ToList();
            //diff = values - brandNames
            var diff = brandNames.Except(values).ToList();

            var newList = diff.Select(item => new MetadataValue(config.MetadataTypeId, item, 100)).ToList();

            if(newList.Count == 0)
                continue;
            
            metadataValueRepository.AddRange(newList);
            await metadataValueRepository.SaveAsync();
            
            logger.Log(LogLevel.Information, $"Added {newList.Count} new metadata values for {config.MetadataType.Name}");
            
            var metadataValuesSpecification = new GetMetadataValueByMetadataTypeIdSpecification(config.MetadataTypeId);
            var metadataValues = metadataValueRepository.GetAll(metadataValuesSpecification).OrderBy(o => o.Value).ToList();

            for (var i = 0; i < metadataValues.Count; i++)
            {
                metadataValues[i].SetOrder(i + 1, "BackgroundJob");
                metadataValueRepository.Update(metadataValues[i]);
            }
            
            await metadataValueRepository.SaveAsync();
        }
        
        logger.Log(LogLevel.Information, "CompatibleBrandSyncWorkerService executed");
    }
}