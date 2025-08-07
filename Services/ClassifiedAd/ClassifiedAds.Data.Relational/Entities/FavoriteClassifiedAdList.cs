using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class FavoriteClassifiedAdList : Entity
{
    public Guid FavoriteClassifiedAdListId { get; protected set; }
    public Guid AccountId { get; protected  set; }
    public string Name { get; protected set; }
    public bool SmsNotification { get; protected set; }
    public bool EmailNotification { get; protected set; }
    
    public virtual ICollection<FavoriteClassifiedAd> FavoriteClassifiedAds { get; protected set; }
    
    private FavoriteClassifiedAdList() { }
    
    public FavoriteClassifiedAdList(Guid accountId, string name, bool smsNotification, bool emailNotification, string createdBy)
    {
        FavoriteClassifiedAdListId = Guid.NewGuid();
        AccountId = accountId;
        Name = name;
        SmsNotification = smsNotification;
        EmailNotification = emailNotification;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Update(string name, bool smsNotification, bool emailNotification, string modifiedBy)
    {
        Name = name;
        SmsNotification = smsNotification;
        EmailNotification = emailNotification;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}