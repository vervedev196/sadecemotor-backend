using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdFilter : Entity
{
    public Guid ClassifiedAdFilterId { get; protected set; }
    public ClassifiedAdFilterType FilterType { get; protected set; }
    public string ImageUrl { get; protected set; }
    public string Title { get; protected set; }
    public string Description { get; protected set; }
    public ClassifiedAdFilterQuery Query { get; protected set; }
    public int Order { get; protected set; }

    private ClassifiedAdFilter()
    {
        
    }

    public ClassifiedAdFilter(ClassifiedAdFilterType filterType, string title, string description, ClassifiedAdFilterQuery query,
        string imageUrl, int order, string createdBy)
    {
        ClassifiedAdFilterId = Guid.NewGuid();
        FilterType = filterType;
        Title = title;
        Description = description;
        Query = query;
        ImageUrl = imageUrl;
        Order = order;
        CreatedUtc = DateTime.UtcNow;
        CreatedBy = createdBy;
    }
    
    public ClassifiedAdFilter(Guid filterId, ClassifiedAdFilterType filterType, string title, string description, ClassifiedAdFilterQuery query,
        string imageUrl, int order, string createdBy) : this(filterType, title, description, query, imageUrl, order, createdBy)
    {
        ClassifiedAdFilterId = filterId;
    }

    public void Update(ClassifiedAdFilterType filterType, string title, string description, ClassifiedAdFilterQuery query,
        string imageUrl, int order, string modifiedBy)
    {
        FilterType = filterType;
        Title = title;
        Description = description;
        Query = query;
        ImageUrl = imageUrl;
        Order = order;
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
}

public class ClassifiedAdFilterQuery
{
    public CategoryType CategoryType { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public List<Guid>? BrandModelIds { get; set; }
    public List<Guid>? VehicleTypeIds { get; set; }
    public decimal? MaxPrice { get; set; }
    public ClassifiedAdFilterOrder? OrderBy { get; set; }
}