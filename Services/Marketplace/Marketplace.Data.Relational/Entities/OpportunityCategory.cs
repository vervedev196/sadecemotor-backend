using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.Data.Relational.Entities;

public class OpportunityCategory : Entity
{
    public Guid OpportunityCategoryId { get; protected set; }
    public string Name { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public string? MobileImageUrl { get; protected set; }
    public string? IconUrl { get; protected set; }
    public bool IsComingSoon { get; protected set; }
    public int? Order {  get; protected set; }
    public bool ShowOnHomepage { get; protected set; }
    public string Slug { get; protected set; }
    public StatusType StatusType { get; protected set; }
    public CategoryType? CategoryType { get;  protected set; }
    public Guid? ParentId { get; protected set; }

    public virtual ICollection<OpportunityCategoryCampaign> OpportunityCategoryCampaigns { get; protected set; }

    private OpportunityCategory()
    {
    }

    public OpportunityCategory(string name, bool isComingSoon, int? order, bool showOnHomepage, StatusType statusType,
                               string? imageUrl, string? mobileImageUrl, string? iconUrl, CategoryType? categoryType, Guid? parentId, string createdBy)
    {
        OpportunityCategoryId = Guid.NewGuid();
        Name = name;
        IsComingSoon = isComingSoon;
        Order = order;
        ShowOnHomepage = showOnHomepage;
        ImageUrl = imageUrl;
        MobileImageUrl = mobileImageUrl;
        IconUrl = iconUrl;
        Slug = name.GenerateSlug();
        StatusType = statusType;
        CategoryType = categoryType;
        ParentId = parentId;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(string name, bool isComingSoon, int? order, bool showOnHomepage, Guid? parentId, string modifiedBy)
    {
        Name = name;
        IsComingSoon = isComingSoon;
        Order = order;
        ShowOnHomepage = showOnHomepage;
        Slug = name.GenerateSlug();
        ParentId = parentId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeName(string name, string modifiedBy)
    {
        Name = name;
        Slug = name.GenerateSlug();

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeIsComingSoon(bool isComingSoon, string modifiedBy)
    {
        IsComingSoon = isComingSoon;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeOrder(int order, string modifiedBy)
    {
        Order = order;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeShowOnHomepage(bool showOnHomepage, string modifiedBy)
    {
        ShowOnHomepage = showOnHomepage;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeImages(string? imageUrl, string? mobileImageUrl, string? iconUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;
        MobileImageUrl = mobileImageUrl;
        IconUrl = iconUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeImageUrl(string? imageUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeMobileImageUrl(string? mobileImageUrl, string modifiedBy)
    {
        MobileImageUrl = mobileImageUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeIconUrl(string? iconUrl, string modifiedBy)
    {
        IconUrl = iconUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeStatusType(StatusType statusType, string modifiedBy)
    {
        StatusType = statusType;
    }
    
    public void ChangeCategoryType(CategoryType statusType, string modifiedBy)
    {
        CategoryType = statusType;
    }

    public void Active(string modifiedBy)
    {
        StatusType = StatusType.Active;
    }

    public void Passive(string modifiedBy)
    {
        StatusType = StatusType.Passive;
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}