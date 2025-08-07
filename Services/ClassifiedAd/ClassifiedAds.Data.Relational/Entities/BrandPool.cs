using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Entities;

public class BrandPool : IEntity
{
    public Guid BrandPoolId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public string Name { get; protected set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedUtc { get; set; }

    private BrandPool()
    {
    }

    public BrandPool(Guid classifiedAdId, string name)
    {
        BrandPoolId = Guid.NewGuid();
        ClassifiedAdId = classifiedAdId;
        Name = name;
    }

    public void Approve(string approvedBy)
    {
        ApprovedBy = approvedBy;
        ApprovedUtc = DateTime.UtcNow;
    }

    public void Update(string name)
    {
        Name = name;
    }
}