using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAd : Entity
{
    public Guid ClassifiedAdId { get; protected set; }
    public Guid? BrandId { get; protected set; }
    public Guid? BrandModelId { get; protected set; }
    public Guid CustomerId { get; protected set; }
    public Guid CategoryId { get; protected set; }
    public Guid? CityId { get; protected set; }
    public Guid? TownId { get; protected set; }
    public int ClassifiedAdNumber { get; protected set; }
    public int ImpressionCount { get; set; }
    public int ExploreViewCount { get; set; }

    public string Slug { get; protected set; }
    public string Title { get; protected set; }
    public string? Description { get; protected set; }
    public Money Price { get; protected set; }
    public CommunicationPreferenceType CommunicationPreference { get; protected set; }
    public ClassifiedAdStatusType Status { get; protected set; }
    public string? ApprovedBy { get; protected set; }
    public DateTime? ApprovedAt { get; protected set; }
    public DateTime? PublicationEndDate { get; protected set; }
    public DateTime? UnPublishDate { get; protected set; }
    public string? Reason { get; protected set; }
    public string? Device { get; protected set; }
    public List<ClassifiedAdPriceHistory> ClassifiedAdPriceHistories { get; protected set; } = new();

    public virtual Brand? Brand { get; protected set; }
    public virtual BrandModel? BrandModel { get; protected set; }
    public virtual Category Category { get; protected set; }
    public virtual City City { get; protected set; }
    public virtual Town Town { get; protected set; }
    public virtual ICollection<Metadata> Metadata { get; protected set; }
    public virtual ICollection<ClassifiedAdMedia> Media { get; protected set; }
    public virtual ICollection<ClassifiedAdAcceleratePackage> AdAcceleratePackages { get; protected set; }
    public virtual ICollection<ClassifiedAdEdit> ClassifiedAdEdit { get; protected set; }

    private ClassifiedAd()
    {
    }

    public ClassifiedAd(Guid customerId, Guid categoryId, Money price, string title, string? description,
        string createdBy)
    {
        ClassifiedAdId = Guid.NewGuid();
        CustomerId = customerId;
        CategoryId = categoryId;
        Title = title;
        Description = description;
        Price = price;
        Slug = title.GenerateSlug();

        ClassifiedAdPriceHistories.Add(new(price, ClassifiedAdPriceChangeHistory.None, createdBy));
        PublicationEndDate = new DateTime(2025, 12, 31, 23, 59, 59);
        
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public string GenerateSlug()
    {
        return string.Empty;
    }

    public void AddBrand(Guid brandId, string createdBy)
    {
        BrandId = brandId;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeBrand(Guid brandId, string modifiedBy)
    {
        BrandId = brandId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void AddBrandModel(Guid brandModelId, string createdBy)
    {
        BrandModelId = brandModelId;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeBrandModel(Guid brandModelId, string modifiedBy)
    {
        BrandModelId = brandModelId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }


    public void ChangeCategory(Guid categoryId, string modifiedBy)
    {
        CategoryId = categoryId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void AddLocation(Guid cityId, Guid townId, string createdBy)
    {
        CityId = cityId;
        TownId = townId;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeLocation(Guid cityId, Guid townId, string modifiedBy)
    {
        CityId = cityId;
        TownId = townId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetCommunicationPreference(CommunicationPreferenceType communicationPreference)
    {
        CommunicationPreference = communicationPreference;
    }

    public void Delete(string deletedBy)
    {
        Status = ClassifiedAdStatusType.Deleted;
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;

        ModifiedBy = deletedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(ClassifiedAdStatusType status, string reason, string modifiedBy)
    {
        if (status == ClassifiedAdStatusType.Active)
        {
            ApprovedBy = modifiedBy;
            UnPublishDate = null;
            ApprovedAt = DateTime.UtcNow;
            PublicationEndDate = new DateTime(2025, 12, 31, 23, 59, 59);
            //PublicationEndDate also set in constructor 
            /*PublicationEndDate = Status == ClassifiedAdStatusType.PendingReview
                ? DateTime.UtcNow.AddDays(30)
                : PublicationEndDate;*/
        }

        if (status == ClassifiedAdStatusType.Passive)
        {
            UnPublishDate = DateTime.UtcNow;
        }

        Status = status;
        Reason = reason;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void UpdateTitle(string title, string modifiedBy)
    {
        Title = title;
        Slug = title.GenerateSlug();

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void UpdateDescription(string? description, string modifiedBy)
    {
        Description = description;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Update(string title, string? description, CommunicationPreferenceType communicationPreference,
        Guid cityId, Guid townId,
        Guid categoryId, string modifiedBy)
    {
        Title = title;
        Description = description;
        CommunicationPreference = communicationPreference;
        CityId = cityId;
        TownId = townId;
        CategoryId = categoryId;
        Slug = title.GenerateSlug();

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdatePrice(Money price, string updatedBy)
    {
        if (Price.Amount != price.Amount)
        {
            var change = Price.Amount > price.Amount
                ? ClassifiedAdPriceChangeHistory.Decrease
                : ClassifiedAdPriceChangeHistory.Increase;
            ClassifiedAdPriceHistories.Add(new ClassifiedAdPriceHistory(price, change, updatedBy));
        }

        Price = price;
    }
    
    public void UpdateDescription(string description)
    {
        Description = description;
    }

    public void IncreaseImpressionCount()
    {
        ImpressionCount++;
    }
    
    public void IncreaseExploreCount()
    {
        ExploreViewCount++;
    }
    
    public string GetCoverImageUrl()
    {
        var coverImage = Media.FirstOrDefault(w => w.IsCover);
        if (coverImage != null)
        {
            return coverImage.Url.ToAbsoluteUrl();
        }
        var image = Media.OrderBy(order => order.Order).FirstOrDefault(f => f.MediaType == ClassifiedAdMediaType.Image);
        return image.Url.ToAbsoluteUrl();
    }

    public void SetDevice(string device)
    {
        Device = device;
    }
}

public class ClassifiedAdPriceHistory
{
    public DateTime Date { get; set; }
    public Money Price { get; set; }
    public ClassifiedAdPriceChangeHistory Change { get; set; }
    public string UpdatedBy { get; set; }

    public ClassifiedAdPriceHistory(Money price, ClassifiedAdPriceChangeHistory change, string updatedBy)
    {
        Price = price;
        Date = DateTime.UtcNow;
        Change = change;
        UpdatedBy = updatedBy;
    }
}