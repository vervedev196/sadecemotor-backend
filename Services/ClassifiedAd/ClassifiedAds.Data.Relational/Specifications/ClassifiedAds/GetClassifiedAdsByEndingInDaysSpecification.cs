using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdsByEndingInDaysSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdsByEndingInDaysSpecification(int day, params string[] includes)
    {
        var criteriaDate = DateTime.UtcNow.AddDays(day);
        Criteria = ad => ad.Status == ClassifiedAdStatusType.Active && ad.PublicationEndDate < criteriaDate;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}