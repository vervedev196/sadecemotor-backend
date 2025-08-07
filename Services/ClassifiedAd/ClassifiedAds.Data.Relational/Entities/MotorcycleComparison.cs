using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MotorcycleComparison : Entity
{
    public Guid MotorcycleComparisonId { get; protected set; }
    public Guid MotorcycleOneId { get; protected set; }
    public Guid MotorcycleTwoId { get; protected set; }
    public Guid? MotorcycleThreeId { get; protected set; }
    public Guid? MotorcycleFourId { get; protected set; }
    public int MotorcycleOneRateCount { get; protected set; }
    public int MotorcycleTwoRateCount { get; protected set; }
    
    public Motorcycle MotorcycleOne  { get; protected set; }
    public Motorcycle MotorcycleTwo  { get; protected set; }
    public Motorcycle? MotorcycleThree  { get; protected set; }
    public Motorcycle? MotorcycleFour  { get; protected set; }
    
    public ICollection<MotorcycleComparisonRating> MotorcycleComparisonRatings { get; protected set; }

    private MotorcycleComparison()
    {
        
    }

    public MotorcycleComparison(Guid motorcycleOneId, Guid motorcycleTwoId, string createdBy)
    {
        var hashOne = motorcycleOneId.GetHashCode();
        var hashTwo = motorcycleTwoId.GetHashCode();
     
        if(hashOne > hashTwo)
        {
            MotorcycleOneId = motorcycleOneId;
            MotorcycleTwoId = motorcycleTwoId;
        }
        else
        {
            MotorcycleOneId = motorcycleTwoId;
            MotorcycleTwoId = motorcycleOneId;
        }
        
        MotorcycleComparisonId = Guid.NewGuid();
        MotorcycleOneRateCount = 0;
        MotorcycleTwoRateCount = 0;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void SetMotorcycleIds(Guid motorcycleOneId, Guid motorcycleTwoId)
    {
        var hashOne = motorcycleOneId.GetHashCode();
        var hashTwo = motorcycleTwoId.GetHashCode();
     
        if(hashOne > hashTwo)
        {
            MotorcycleOneId = motorcycleOneId;
            MotorcycleTwoId = motorcycleTwoId;
        }
        else
        {
            MotorcycleOneId = motorcycleTwoId;
            MotorcycleTwoId = motorcycleOneId;
        }
    }
    
    public void SetMotorcycleRates(int countOne, int countTwo)
    {
        MotorcycleOneRateCount = countOne;
        MotorcycleTwoRateCount = countTwo;
    }

    public void IncraseMotorcycleRate(Guid motorcycleId)
    {
        if(motorcycleId == MotorcycleOneId) MotorcycleOneRateCount++;
        if(motorcycleId == MotorcycleTwoId) MotorcycleTwoRateCount++;
    }
}