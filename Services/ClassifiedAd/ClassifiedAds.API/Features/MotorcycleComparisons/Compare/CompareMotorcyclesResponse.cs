using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Compare;

public class CompareMotorcyclesResponse
{
    public string ShareUrl { get; set; }
    public List<MotorcycleResponse> Motorcycles { get; set; }
    public Guid? VotedMotorcycleId { get; set; }
    public List<CompareMetadataList> MetadataList { get; set; }
}

public class CompareMetadataList
{
    public string GroupName { get; set; }
    public List<string> Metadata { get; set; }
}

public class MotorcycleResponse
{
    public Guid MotorcycleId { get; set; }
    public string BrandName { get; set; }
    public string BrandImageUrl { get; set; }
    public string ModelName { get; set; }
    public Guid BrandModelId { get; set; }
    public string VehicleTypeName { get; set; }
    public double Rate { get; set; }
    public int VoteCount { get; set; }
    public string ImageUrl { get; set; }
    
    public List<MotorcycleMetadataGroupResponse> MetadataGroup { get; set; }
    public List<MotorcycleEditorReviewResponse> EditorReview { get; set; }
}

public class MotorcycleMetadataGroupResponse(string groupName, List<MotorcycleMetadataResponse> metadata)
{
    public string GroupName { get; } = groupName;
    public List<MotorcycleMetadataResponse> Metadata { get; } = metadata;
}

public class MotorcycleMetadataResponse(string type, string value)
{
    public string Type { get; set; } = type;
    public string Value { get; set; } = value;
}

public class MotorcycleEditorReviewResponse
{
    public string EditorFullname { get; set; }
    public string ReviewText { get; protected set; }
    public double Rate { get; protected set; }
}