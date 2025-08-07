using SadeceMotor.Shared.Contracts.Notification;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

public record ClassifiedAdSummary(
    Guid ClassifiedAdId,
    Guid AccountId,
    int ListingNumber,
    string? Title,
    decimal Price,
    decimal? OldPrice,
    string? Currency,
    string? ImageUrl,
    string? Location,
    DateTime? ApprovedAt,
    List<string?>? Metadata,
    string? slug) : INotificationData{}