using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.ValueObjects;

public record ClassifiedAdMetadataEdit(Guid MetadataTypeId, Guid? MetadataValueId, string? Value, MetadataFormType FormType);
public record ClassifiedAdEditData(Guid? BrandId, Guid? BrandModelId, Guid? CityId, Guid? TownId, string Title, string? Description, Money Price, CommunicationPreferenceType CommunicationPreference, List<ClassifiedAdMetadataEdit> ClassifiedAdMetadataEdits);
public record ClassifiedAdEditImageData(Guid MediaId, string Url, bool IsCover, int Order, ClassifiedAdMediaType MediaType);