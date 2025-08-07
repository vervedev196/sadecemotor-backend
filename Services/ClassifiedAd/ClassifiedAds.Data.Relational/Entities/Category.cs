using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Category : Entity
{
    public Guid CategoryId { get; protected set; }
    public Guid? ParentCategoryId { get; protected set; }
    public string Name { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public bool? BigCoverPhoto { get; protected set; }
    public CategoryType CategoryType { get; protected set; }
    public int Order { get; protected set; }
    public string Slug { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual Category ParentCategory { get; protected set; }
    public virtual ICollection<MetadataType> MetadataTypes { get; protected set; }
    public virtual ICollection<MetadataForm> MetadataForms { get; protected set; }
    public virtual ICollection<Brand> Brands { get; protected set; }
    public virtual ICollection<Category> ChildCategories { get; protected set; }

    private Category()
    {
    }

    public Category(string name, string imageUrl, bool bigCoverPhoto, CategoryType categoryType, int order)
    {
        ImageUrl = imageUrl;
        BigCoverPhoto = bigCoverPhoto;
        CategoryId = Guid.NewGuid();
        Name = name;
        CategoryType = categoryType;
        Order = order;
    }

    public Category(string name, Guid? parentCategoryId, string imageUrl, bool bigCoverPhoto, CategoryType categoryType, int order, string slug)
        : this(name, imageUrl, bigCoverPhoto, categoryType, order)
    {
        ParentCategoryId = parentCategoryId;
        Slug = slug;
    }

    public Category(Guid categoryId, string name, Guid? parentCategoryId, string imageUrl, bool bigCoverPhoto, CategoryType categoryType, int order, string slug)
        : this(name, parentCategoryId, imageUrl, bigCoverPhoto, categoryType, order, slug)
    {
        CategoryId = categoryId;
    }

    public void Update(string name, string imageUrl, bool bigCoverPhoto, string slug, int order)
    {
        Name = name;
        ImageUrl = imageUrl;
        BigCoverPhoto = bigCoverPhoto;
        Order = order;
        Slug = slug;
    }
    
    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}