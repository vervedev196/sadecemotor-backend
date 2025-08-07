using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Search;

public class ClassifiedAdEditSearchResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public Guid ClassifiedAdId { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public string Title { get; set; }
    public ClassifiedAdChangeStatusType ChangeStatusType { get; set; }
    public DateTime CreatedUtc { get; set; }
    
    public ClassifiedAdEditSearchResponseAccount Account { get; set; }
}

public class ClassifiedAdEditSearchResponseAccount
{
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}