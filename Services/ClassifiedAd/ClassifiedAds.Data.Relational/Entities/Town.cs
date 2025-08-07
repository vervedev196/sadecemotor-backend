using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Entities;

public class Town : IEntity
{
    public Guid TownId { get; protected set; }
    public Guid CityId { get; protected set; }
    public string Name { get; protected set; }
    public string Slug { get; protected set; }
    public DateTime? LastClassifiedAdDate { get; protected set; }

    public virtual City City { get; protected set; }
    public virtual ICollection<ClassifiedAd> ClassifiedAds { get; protected set; }

    private Town()
    {
    }

    public Town(Guid cityId, string name)
    {
        TownId = Guid.NewGuid();
        CityId = cityId;
        Name = name;
    }

    public Town(Guid townId, Guid cityId, string name, string slug) : this(cityId, name)
    {
        TownId = townId;
        Slug = slug;
    }
    
    public void SetLastClassifiedAdDate(DateTime? lastClassifiedAdDate)
    {
        LastClassifiedAdDate = lastClassifiedAdDate;
    }
}