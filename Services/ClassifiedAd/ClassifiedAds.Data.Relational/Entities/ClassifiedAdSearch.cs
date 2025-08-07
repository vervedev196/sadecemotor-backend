using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class ClassifiedAdSearch : Entity
{
    public Guid ClassifiedAdSearchId { get; protected set; }
    public Guid? AccountId { get; set; }
    public string? SearchTerm { get; set; }

    public string? SearchResponse { get; set; }

    public DateTime SearchDate { get; set; }


    private ClassifiedAdSearch()
    {
        
    }


    public ClassifiedAdSearch(Guid? accountId, string searchTerm)
    {
        ClassifiedAdSearchId = Guid.NewGuid();
        SearchDate = DateTime.UtcNow;
        AccountId = accountId;
        SearchTerm = searchTerm;
    }

    public void SetResponse(string searchResponse)
    {
        SearchResponse = searchResponse;
    } 
}