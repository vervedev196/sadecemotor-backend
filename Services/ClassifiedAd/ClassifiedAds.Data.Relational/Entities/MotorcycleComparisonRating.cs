using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MotorcycleComparisonRating : Entity
{
    public Guid MotorcycleComparisonRatingId { get; protected set; }
    public Guid MotorcycleComparisonId { get; protected set; }
    public Guid MotorcycleId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public bool Rate { get; protected set; }
    
    public MotorcycleComparison MotorcycleComparison { get; protected set; }

    private MotorcycleComparisonRating()
    {
        
    }

    public MotorcycleComparisonRating(Guid motorcycleComparisonId, Guid motorcycleId, Guid accountId)
    {
        MotorcycleComparisonRatingId = Guid.NewGuid();
        MotorcycleComparisonId = motorcycleComparisonId;
        MotorcycleId = motorcycleId;
        AccountId = accountId;
        Rate = true;
    }
    
    public void SetComparisonId(Guid motorcycleComparisonId)
    {
        MotorcycleComparisonId = motorcycleComparisonId;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}