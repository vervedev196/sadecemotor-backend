using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class DataImport : Entity
{
    public Guid Id { get; protected set; }
    public string FileName { get; protected set; }
    public string FileUrl { get; protected set; }
    public ImportType Type { get; protected set; }
    public StatusType Status { get; protected set; }
    public string StatusDescription { get; protected set; }
    public DateTime? OperationStartDate { get; protected set; }
    public DateTime? OperationEndDate { get; protected set; }
    
    private DataImport()
    {
    }
    
    public DataImport(string fileUrl, ImportType type, string fileName, string createdBy)
    {
        Id = Guid.NewGuid();
        FileUrl = fileUrl;
        Type = type;
        FileName = fileName;
        Status = StatusType.Waiting;
        StatusDescription = "Bekliyor.";
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedUtc = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }
    
    public void UpdateImportType(ImportType type, string modifiedBy)
    {
        Type = type;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void StartOperation(string modifiedBy)
    {
        Status = StatusType.InProgress;
        StatusDescription = "Başladı.";
        OperationStartDate = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void CompleteOperation(StatusType statusType, string statusDescription, string modifiedBy)
    {
        Status = statusType;
        StatusDescription = statusDescription;
        OperationEndDate = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}