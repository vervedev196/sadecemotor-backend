namespace ClassifiedAds.Data.Relational.ValueObjects;

public record AnyComplaintByCustomersGroup(Guid customerId, bool hasComplaint);