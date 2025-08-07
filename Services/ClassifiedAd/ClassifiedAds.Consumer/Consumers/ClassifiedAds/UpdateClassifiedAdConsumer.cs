using ClassifiedAds.Consumer.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MassTransit;
using Microsoft.Extensions.Logging;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class UpdateClassifiedAdConsumer(
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IElasticClassifiedAdRepository elasticClassifiedAdRepository,
    IBus bus,
    ILogger<UpdateClassifiedAdConsumer> logger) : IConsumer<ClassifiedAdUpdatedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdUpdatedEvent> context)
    {
        await SendClassifiedAdToElasticSearch(context.Message.ClassifiedAdId);
    }
    
    private async Task SendClassifiedAdToElasticSearch(Guid classifiedAdId)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(classifiedAdId, "Brand",
            "BrandModel",
            "BrandModel.VehicleType",
            "Category",
            "City",
            "Town",
            "Metadata.Type",
            "Metadata.Type.MetadataTypeConfig",
            "Metadata.Value",
            "Media",
            "AdAcceleratePackages");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new DatabaseException($"ClassifiedAdId: {classifiedAdId} not found.");
        }

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification).ToList();
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var featuredMetadata = classifiedAd.Metadata.Where(w =>
                w.MetadataTypeId != null && showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value))
            .ToList();
        
        featuredMetadata = showInListMetadataTypeIds.Join(featuredMetadata, o => o, i => i.MetadataTypeId!.Value, (o, i) => i).ToList();

        var kilometerVal = classifiedAd.Metadata.FirstOrDefault(f =>
            f.Type.MetadataTypeConfig is { ConstantType: MetadataConstantType.Kilometer })?.Text ?? "0";
        int.TryParse(kilometerVal, out var kilometer);

        var yearVal = classifiedAd.Metadata.FirstOrDefault(f =>
                f.Type.MetadataTypeConfig is { ConstantType: MetadataConstantType.Year })
            ?.Text ?? "0";
        int.TryParse(yearVal, out var year);


        var commercialTitle = string.Empty;
        var account = await IdentityGrpcClient.GetAccountDetailById(classifiedAd.CustomerId);
        if (account != null && account.AccountType == AccountType.Business.ToString())
        {
            commercialTitle = account.CompanyName;
        }
        
        var data = new ClassifiedAd
        {
            Id = classifiedAd.ClassifiedAdId,
            BrandId = classifiedAd.BrandId,
            BrandModelId = classifiedAd.BrandModelId,
            CustomerId = classifiedAd.CustomerId,
            CategoryId = classifiedAd.CategoryId,
            CityId = classifiedAd.CityId,
            TownId = classifiedAd.TownId,
            ClassifiedAdNumber = classifiedAd.ClassifiedAdNumber,
            Slug = $"{classifiedAd.Slug}-{classifiedAd.ClassifiedAdNumber}",
            Title = classifiedAd.Title,
            Description = classifiedAd.Description,
            Price = classifiedAd.Price.Amount,
            Currency = classifiedAd.Price.Currency,
            CommunicationPreference = (ElasticCommunicationPreferenceType)classifiedAd.CommunicationPreference,
            Status = (ElasticClassifiedAdStatusType)classifiedAd.Status,
            ApprovedBy = classifiedAd.ApprovedBy,
            ApprovedAt = classifiedAd.ApprovedAt,
            CreatedUtc = classifiedAd.CreatedUtc,
            PublicationEndDate = classifiedAd.PublicationEndDate,
            UnPublishDate = classifiedAd.PublicationEndDate,
            Reason = classifiedAd.Reason,
            CommercialTitle = commercialTitle,
            ClassifiedAdPriceHistories = classifiedAd.ClassifiedAdPriceHistories.Select(s =>
                new ClassifiedAdPriceHistory
                {
                    Date = s.Date,
                    Price = s.Price.Amount,
                    Currency = s.Price.Currency
                }).ToList(),
            Brand = classifiedAd.BrandId != null
                ? new Brand
                {
                    Id = classifiedAd.BrandId.Value,
                    Name = classifiedAd.Brand?.Name,
                    Slug = classifiedAd.Brand?.Slug
                }
                : null,
            BrandModel = classifiedAd.BrandModelId != null
                ? new BrandModel
                {
                    Id = classifiedAd.BrandModelId.Value,
                    Name = classifiedAd.BrandModel?.Name,
                    Slug = classifiedAd.BrandModel?.Slug,
                    VehicleType = classifiedAd.BrandModel?.VehicleType != null
                        ? new VehicleType()
                        {
                            Id = classifiedAd.BrandModel.VehicleType.VehicleTypeId,
                            Name = classifiedAd.BrandModel.VehicleType.Name,
                            Slug = classifiedAd.BrandModel.VehicleType.Name.GenerateSlug()
                        }
                        : null
                }
                : null,
            Category = new Category
            {
                Id = classifiedAd.CategoryId,
                Name = classifiedAd.Category.Name,
                CategoryType = (ElasticCategoryType)classifiedAd.Category.CategoryType,
                Slug = classifiedAd.Category.Slug,
                ParentId = classifiedAd.Category.ParentCategoryId
            },
            City = classifiedAd.CityId != null
                ? new City
                {
                    Id = classifiedAd.CityId.Value,
                    Name = classifiedAd.City?.Name,
                    Slug = classifiedAd.City?.Slug
                }
                : null,
            Town = classifiedAd.TownId != null
                ? new Town
                {
                    Id = classifiedAd.TownId.Value,
                    Name = classifiedAd.Town?.Name,
                    Slug = classifiedAd.Town?.Slug
                }
                : null,
            Metadata = classifiedAd.Metadata.Select(s => new Metadata
            {
                Id = s.MetadataId,
                MetadataTypeId = s.MetadataTypeId,
                MetadataType = s.Type.Name,
                MetadataValueId = s.MetadataValueId,
                MetadataValue = s.Value?.Value,
                MetadataNumericValue = s.Text != null ? ConvertToInt32(s.Text) : null,
                Order = s.Value?.Order,
                Text = s.Text,
                TypeSlug = s.Type.Name.GenerateSlug(),
                ValueSlug = s.MetadataValueId != null ? s.Value.Value.GenerateSlug() : s.Text.GenerateSlug(),
                FormType = (ElasticMetadataFormType)s.MetadataFormType,
                Config = s.Type?.MetadataTypeConfig != null ? new MetadataConfig()
                {
                    Order = s.Type.MetadataTypeConfig.Order,
                    ConstantType = (ElasticMetadataConstantType)s.Type.MetadataTypeConfig.ConstantType
                } : null,
                Suffix = s.Type?.Suffix
            }).ToList(),
            FeaturedMetadata = featuredMetadata.Select(s => new Metadata
            {
                Id = s.MetadataId,
                MetadataTypeId = s.MetadataTypeId,
                MetadataType = s.Type.Name,
                MetadataValueId = s.MetadataValueId,
                MetadataValue = s.Value?.Value,
                Text = s.Text,
                FormType = (ElasticMetadataFormType)s.MetadataFormType,
                Suffix = s.Type.Suffix?.ToLower()
            }).ToList(),
            Media = classifiedAd.Media.Select(s => new ClassifiedAdMedia
            {
                Id = s.ClassifiedAdMediaId,
                Url = s.Url,
                Type = (ElasticClassifiedAdMediaType)s.MediaType,
                Order = s.Order,
                IsCover = s.IsCover
            }).ToList(),
            AcceleratePackages = classifiedAd.AdAcceleratePackages.Select(s => new ClassifiedAdAcceleratePackage
            {
                Id = s.ClassifiedAdAcceleratePackageId,
                Price = s.Price.Amount,
                Currency = s.Price.Currency,
                AcceleratePlace = (ElasticAcceleratePlace)s.AcceleratePlace,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Status = (ElasticAcceleratePackageStatus)s.Status
            }).ToList(),
            ExtraFields = new ExtraFields()
            { 
                Kilometer = kilometer,
                Year = year
            },
            ViewCounts = new ViewCounts
            {
                DetailViewCount = classifiedAd.ImpressionCount,
                ExploreViewCount = classifiedAd.ExploreViewCount
            }
        };

        data.FeaturedMetadata.ForEach(f =>
        {
            if (metadataTypeConfigs.FirstOrDefault(fx => fx.MetadataTypeId == f.MetadataTypeId)?.ConstantType !=
                MetadataConstantType.Kilometer)
            {
                f.Suffix = null;
            }
        });
        
        elasticClassifiedAdRepository.Update(data);
    }
  
    private static int? ConvertToInt32(string? value)
    {
        return int.TryParse(value, out var result) ? result : null;
    }
    
    
}

public class UpdateClassifiedAdConsumerDefinition : ConsumerDefinition<UpdateClassifiedAdConsumer>
{
    public UpdateClassifiedAdConsumerDefinition()
    {
        EndpointName = "update_classified_ad";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<UpdateClassifiedAdConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}