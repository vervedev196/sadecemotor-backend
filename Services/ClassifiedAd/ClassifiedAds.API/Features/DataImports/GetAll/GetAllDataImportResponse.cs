using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.DataImports.GetAll;

public class GetAllDataImportResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public ImportType Type { get; set; }
    public StatusType Status { get; set; }
    public string StatusDescription { get; set; }
    public DateTime? CreatedUtc { get; set; }
    public DateTime? OperationStartDate { get; set; }
    public DateTime? OperationEndDate { get; set; }
    public string CreatedBy { get; set; }
}