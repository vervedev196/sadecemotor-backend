using ClassifiedAds.Consumer.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using ClassifiedAds.Data.Relational.Specifications.VehicleTypes;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class UpdateClassifiedAdReferenceEntitiesConsumer(
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    ICategoryRepository categoryRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IVehicleTypeRepository vehicleTypeRepository) : IConsumer<ClassifiedAdApprovedEvent>, IConsumer<ClassifiedAdUpdatedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdApprovedEvent> context)
    {
        var classifiedAd = classifiedAdRepository.Get(new GetClassifiedAdByIdSpecification(context.Message.ClassifiedAdId));

        if (classifiedAd == null)
        {
            throw new DatabaseException($"ClassifiedAdId: {context.Message.ClassifiedAdId} not found.");
        }
        
        await SetActivatedClassifiedAdEntities(classifiedAd);
    }

    public async Task Consume(ConsumeContext<ClassifiedAdUpdatedEvent> context)
    {
        var classifiedAd = classifiedAdRepository.Get(new GetClassifiedAdByIdSpecification(context.Message.ClassifiedAdId));

        if (classifiedAd == null)
        {
            throw new DatabaseException($"ClassifiedAdId: {context.Message.ClassifiedAdId} not found.");
        }

        if (classifiedAd.Status == ClassifiedAdStatusType.Active)
        {   
            await SetActivatedClassifiedAdEntities(classifiedAd);
        }
        else
        {
            await SetDeactivatedClassifiedAdEntities(classifiedAd);
        }
        
    }
    
    private async Task SetActivatedClassifiedAdEntities(ClassifiedAd classifiedAd)
    {
        var category = categoryRepository.Get(new GetCategoryByIdSpecification(classifiedAd.CategoryId));
        
        if (category == null)
        {
            throw new DatabaseException($"CategoryId: {classifiedAd.CategoryId} not found.");
        }

        if (category.LastClassifiedAdDate != null)
        {
            category.SetLastClassifiedAdDate(null);
            categoryRepository.Update(category);
        }
        
        if (classifiedAd.BrandId != null)
        {
            var brand = brandRepository.Get(new GetBrandByIdSpecification(classifiedAd.BrandId.Value));
            
            if (brand == null)
            {
                throw new DatabaseException($"BrandId: {classifiedAd.BrandId} not found.");
            }
            
            if (brand.LastClassifiedAdDate != null)
            {
                brand.SetLastClassifiedAdDate(null, "ClassifiedAd Create Event");
                brandRepository.Update(brand);
            }
        }
        
        if (classifiedAd.BrandModelId != null)
        {
            var brandModel = brandModelRepository.Get(new GetBrandModelByIdSpecification(classifiedAd.BrandModelId.Value));
            
            if (brandModel == null)
            {
                throw new DatabaseException($"BrandModelId: {classifiedAd.BrandModelId} not found.");
            }

            if (brandModel.LastClassifiedAdDate != null)
            {
                brandModel.SetLastClassifiedAdDate(null, "ClassifiedAd Create Event");
                brandModelRepository.Update(brandModel);
            }
            
            var vehicleType = vehicleTypeRepository.Get(new GetVehicleTypeByIdSpecification(brandModel.VehicleTypeId));
            
            if (vehicleType == null)
            {
                throw new DatabaseException($"VehicleTypeId: {brandModel.VehicleTypeId} not found.");
            }
            
            if (vehicleType.LastClassifiedAdDate != null)
            {
                vehicleType.SetLastClassifiedAdDate(null);
                vehicleTypeRepository.Update(vehicleType);
            }
        }

        if(classifiedAd.CityId != null)
        {
            var city = cityRepository.Get(new GetCityByIdSpecification(classifiedAd.CityId.Value));
            
            if (city == null)
            {
                throw new DatabaseException($"CityId: {classifiedAd.CityId} not found.");
            }
            
            if (city.LastClassifiedAdDate != null)
            {
                city.SetLastClassifiedAdDate(null);
                cityRepository.Update(city);
            }
        }

        if (classifiedAd.TownId != null)
        {
            var town = townRepository.Get(new GetTownByIdSpecification(classifiedAd.TownId.Value));
            
            if (town == null)
            {
                throw new DatabaseException($"TownId: {classifiedAd.TownId} not found.");
            }
            
            if (town.LastClassifiedAdDate != null)
            {
                town.SetLastClassifiedAdDate(null);
                townRepository.Update(town);
            }
        }

        await classifiedAdRepository.SaveAsync();
    }
    
    private async Task SetDeactivatedClassifiedAdEntities(ClassifiedAd classifiedAd)
    {
        var category = categoryRepository.Get(new GetCategoryByIdSpecification(classifiedAd.CategoryId));

        if (category == null)
        {
            throw new DatabaseException($"CategoryId: {classifiedAd.CategoryId} not found.");
        }

        var classifiedAdCountByCategorySpecification =
            new GetClassifiedAdByCategoryIdAndStatusSpecification(category.CategoryId, ClassifiedAdStatusType.Active);
        var classifiedAdCountByCategory = classifiedAdRepository.Count(classifiedAdCountByCategorySpecification);
        
        if(classifiedAdCountByCategory == 0)
        {
            category.SetLastClassifiedAdDate(DateTime.UtcNow);
            categoryRepository.Update(category);
        }

        if (classifiedAd.BrandId != null)
        {
            var brand = brandRepository.Get(new GetBrandByIdSpecification(classifiedAd.BrandId.Value));

            if (brand == null)
            {
                throw new DatabaseException($"BrandId: {classifiedAd.BrandId} not found.");
            }

            if (brand.LastClassifiedAdDate != null)
            {
                brand.SetLastClassifiedAdDate(null, "ClassifiedAd Create Event");
                brandRepository.Update(brand);
            }
            
            var classifiedAdCountByBrandSpecification =
                new GetClassifiedAdByBrandIdAndStatusSpecification(classifiedAd.BrandId.Value, ClassifiedAdStatusType.Active);
            var classifiedAdCountByBrand = classifiedAdRepository.Count(classifiedAdCountByBrandSpecification);
        
            if(classifiedAdCountByBrand == 0)
            {
                brand.SetLastClassifiedAdDate(DateTime.UtcNow, "ClassifiedAd Create Event");
                brandRepository.Update(brand);
            }
        }
        
        if (classifiedAd.BrandModelId != null)
        {
            var brandModel =
                brandModelRepository.Get(new GetBrandModelByIdSpecification(classifiedAd.BrandModelId.Value));

            if (brandModel == null)
            {
                throw new DatabaseException($"BrandModelId: {classifiedAd.BrandModelId} not found.");
            }

            if (brandModel.LastClassifiedAdDate != null)
            {
                brandModel.SetLastClassifiedAdDate(null, "ClassifiedAd Create Event");
                brandModelRepository.Update(brandModel);
            }
            
            var classifiedAdCountByBrandModelSpecification =
                new GetClassifiedAdByBrandModelIdAndStatusSpecification(classifiedAd.BrandModelId.Value, ClassifiedAdStatusType.Active);
            var classifiedAdCountByBrandModel = classifiedAdRepository.Count(classifiedAdCountByBrandModelSpecification);
            
            if(classifiedAdCountByBrandModel == 0)
            {
                brandModel.SetLastClassifiedAdDate(DateTime.UtcNow, "ClassifiedAd Create Event");
                brandModelRepository.Update(brandModel);
            }
        }

        if (classifiedAd.CityId != null)
        {
            var city = cityRepository.Get(new GetCityByIdSpecification(classifiedAd.CityId.Value));

            if (city == null)
            {
                throw new DatabaseException($"CityId: {classifiedAd.CityId} not found.");
            }

            if (city.LastClassifiedAdDate != null)
            {
                city.SetLastClassifiedAdDate(null);
                cityRepository.Update(city);
            }
            
            var classifiedAdCountByCitySpecification =
                new GetClassifiedAdByCityIdAndStatusSpecification(classifiedAd.CityId.Value, ClassifiedAdStatusType.Active);
            var classifiedAdCountByCity = classifiedAdRepository.Count(classifiedAdCountByCitySpecification);
            
            if(classifiedAdCountByCity == 0)
            {
                city.SetLastClassifiedAdDate(DateTime.UtcNow);
                cityRepository.Update(city);
            }
        }

        if (classifiedAd.TownId != null)
        {
            var town = townRepository.Get(new GetTownByIdSpecification(classifiedAd.TownId.Value));

            if (town == null)
            {
                throw new DatabaseException($"TownId: {classifiedAd.TownId} not found.");
            }

            if (town.LastClassifiedAdDate != null)
            {
                town.SetLastClassifiedAdDate(null);
                townRepository.Update(town);
            }
            
            var classifiedAdCountByTownSpecification =
                new GetClassifiedAdByTownIdAndStatusSpecification(classifiedAd.TownId.Value, ClassifiedAdStatusType.Active);
            var classifiedAdCountByTown = classifiedAdRepository.Count(classifiedAdCountByTownSpecification);
            
            if(classifiedAdCountByTown == 0)
            {
                town.SetLastClassifiedAdDate(DateTime.UtcNow);
                townRepository.Update(town);
            }
        }

        await classifiedAdRepository.SaveAsync();
    }
}

public class UpdateClassifiedAdReferenceEntitiesConsumerDefinition : ConsumerDefinition<UpdateClassifiedAdReferenceEntitiesConsumer>
{
    public UpdateClassifiedAdReferenceEntitiesConsumerDefinition()
    {
        EndpointName = "update_classified_ad_reference_entities";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<UpdateClassifiedAdReferenceEntitiesConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
    
}