using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetEndedActiveClassifiedAdsSpecification : BaseSpecification<ClassifiedAd>
{
    public GetEndedActiveClassifiedAdsSpecification(params string[] includes)
    {
        Criteria = ad => ad.Status == ClassifiedAdStatusType.Active && ad.PublicationEndDate < DateTime.UtcNow;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}