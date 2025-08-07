using MassTransit;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.Search;

public record ClassifiedAdsSearchedEvent(string SearchTerm, Guid? AccountId);