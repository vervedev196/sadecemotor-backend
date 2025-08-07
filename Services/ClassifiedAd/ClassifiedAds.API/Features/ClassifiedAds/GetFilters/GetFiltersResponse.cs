using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetFilters;

public class GetFiltersResponse
{
    public Guid Id { get; set; }
    public int Order { get; set; }
    public string Name { get; set; }
    public string Label { get; set; }
    public string Placeholder { get; set; }
    public ControlType ControlType { get; set; }
    public bool MultipleSelection { get; set; }
    public List<GetFiltersValue> Values { get; set; }
    public List<MetadataFormValidation> ValidationRules { get; set; }
}

public class GetFiltersValue
{
    public Guid Id { get; set; }
    public string Value { get; set; }
}