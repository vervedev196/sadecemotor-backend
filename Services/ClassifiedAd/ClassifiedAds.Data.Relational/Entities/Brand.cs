using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Brand : Entity
{
    public Guid BrandId { get; protected set; }
    public Guid CategoryId { get; protected set; }
    public string Name { get; protected set; }
    public string ImageUrl { get; protected set; }
    public int? FeaturedOrder { get; protected set; }
    public string Slug { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual ICollection<BrandModel> Models { get; protected set; }
    public Category Category { get; protected set; }

    private Brand()
    {
    }

    public Brand(Guid categoryId, string name, string imageUrl, int? featuredOrder, string createdBy, string slug)
    {
        BrandId = Guid.NewGuid();
        Name = name;
        ImageUrl = imageUrl;
        CategoryId = categoryId;
        FeaturedOrder = featuredOrder;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
        Slug = slug;
    }

    public Brand(Guid brandId, Guid categoryId, string name, string imageUrl, int? featuredOrder, string createdBy, string slug) : this(categoryId, name, imageUrl, featuredOrder, createdBy, slug)
    {
        BrandId = brandId;
    }

    public void UpdateName(string name, string slug, int? featuredOrder, string modifiedBy)
    {
        Name = name;
        Slug = slug;
        FeaturedOrder = featuredOrder;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Update(string name, string slug, string imageUrl, int? featuredOrder, string modifiedBy)
    {
        Name = name;
        Slug = slug;
        ImageUrl = imageUrl;
        FeaturedOrder = featuredOrder;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetFeaturedOrder(int? featuredOrder, string modifiedBy)
    {
        FeaturedOrder = featuredOrder;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate, string modifiedBy)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Delete(string deletedBy)
    {
        DeletedUtc = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }
}