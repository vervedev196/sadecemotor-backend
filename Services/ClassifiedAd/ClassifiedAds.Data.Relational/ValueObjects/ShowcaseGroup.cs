using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.Data.Relational.ValueObjects;

public record ShowcaseGroup(Guid? GroupId, IEnumerable<ClassifiedAd> ClassifiedAd);