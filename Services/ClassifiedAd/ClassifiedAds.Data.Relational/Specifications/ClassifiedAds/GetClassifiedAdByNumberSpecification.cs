using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdByNumberSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByNumberSpecification(int classifiedAdNumber, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdNumber == classifiedAdNumber;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetClassifiedAdByNumberSpecification(int classifiedAdNumber, ClassifiedAdStatusType status, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdNumber == classifiedAdNumber && 
                         ad.Status == status;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}