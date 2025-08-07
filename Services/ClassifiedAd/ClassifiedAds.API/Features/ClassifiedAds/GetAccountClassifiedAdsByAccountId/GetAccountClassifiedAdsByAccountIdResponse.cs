using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdsByAccountId;

public class GetAccountClassifiedAdsByAccountIdResponse
{
    public Guid Id { get; set; }
    public string ClassifiedAdNumber { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
    public CategoryType CategoryType { get; set; }
    public string CategoryName { get; set; }
    public Money Price { get; set; }
    public string Location { get; set; }
    public List<GetAccountClassifiedAdsByAccountIdMetadataModel> Metadata { get; set; }
}

public class GetAccountClassifiedAdsByAccountIdMetadataModel
{
    public Guid MetadataTypeId { get; set; }
    public string MetadataType { get; set; }
    public string MetadataValue { get; set; }
}