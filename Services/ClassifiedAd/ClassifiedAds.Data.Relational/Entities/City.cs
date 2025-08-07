using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Entities;

public class City : IEntity
{
    public Guid CityId { get; protected set; }
    public string Name { get; protected set; }
    public string Slug { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual ICollection<ClassifiedAd> ClassifiedAds { get; protected set; }
    public virtual ICollection<Town> Towns { get; protected set; }

    private City()
    {
    }

    public City(string name)
    {
        CityId = Guid.NewGuid();
        Name = name;
    }

    public City(Guid cityId, string name, string slug) : this(name)
    {
        CityId = cityId;
        Slug = slug;
    }
    
    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
    }
}