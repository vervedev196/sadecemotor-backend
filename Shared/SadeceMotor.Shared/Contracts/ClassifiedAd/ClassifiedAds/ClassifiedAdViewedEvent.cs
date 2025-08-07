namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdViewedEvent(Guid ClassifiedAdId);
public record ClassifiedAdListViewedEvent(List<Guid> ClassifiedAdIds, bool IsBrandView, bool IsCategoryView);