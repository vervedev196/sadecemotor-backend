using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClassifiedAds.API.Features.MetadataForms.Search;

public class SearchMetadataFormsResponse
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public string CategoryName { get; set; }
    public Guid MetadataTypeId { get; set; }
    public string MetadataTypeName { get; set; }
    public MetadataFormType FormType { get; set; }
    public ControlType ControlType { get; set; }
    public int Order { get; set; }
    public string Label { get; set; }
    public MaskType MaskType { get; set; }
    public string Placeholder { get; set; }
    public bool MultipleSelection { get; set; }
    public bool Required { get; set; }
    public bool Filterable { get; set; }
    public List<MetadataFormValidation> ValidationRules { get; set; }
}