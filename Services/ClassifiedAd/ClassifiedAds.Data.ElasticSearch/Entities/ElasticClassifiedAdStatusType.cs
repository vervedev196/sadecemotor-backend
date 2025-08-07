namespace ClassifiedAds.Data.ElasticSearch.Entities;

public enum ElasticClassifiedAdStatusType
{
    Draft,
    PendingReview,
    Active,
    Passive,
    Rejected,
    Ended,
    Deleted,
    DeletedDraft
}