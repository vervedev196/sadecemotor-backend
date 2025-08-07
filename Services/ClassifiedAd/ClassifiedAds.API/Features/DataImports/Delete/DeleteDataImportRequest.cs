using MediatR;

namespace ClassifiedAds.API.Features.DataImports.Delete;

public class DeleteDataImportRequest(Guid dataImportId, string deletedBy) : IRequest
{
    public Guid Id { get; } = dataImportId;
    public string DeletedBy { get; } = deletedBy;
}