using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.Data.Relational.ValueObjects;

public record MetadataFormOption(string Label, string Value);

public record MetadataFormValidation(MetadataFormValidationType Type, string Value);