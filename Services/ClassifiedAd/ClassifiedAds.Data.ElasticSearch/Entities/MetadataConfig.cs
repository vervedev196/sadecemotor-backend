using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class MetadataConfig
{
    [Number(NumberType.Integer, Name = "order")]
    public int Order { get; set; }

    [Number(NumberType.Integer, Name = "constant_type")]
    public ElasticMetadataConstantType ConstantType { get; set; }
}