using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.DataImports.Create;

public class CreateDataImportResponse
{
    public Guid Id { get; set; }
    public string FileUrl { get; set; }
    public ImportType Type { get; set; }
    public string FileName { get; set; }
    public StatusType Status { get; set; }
    public string CreatedBy { get; set; }
}