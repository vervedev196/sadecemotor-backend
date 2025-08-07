using ClassifiedAds.Data.Relational.Enums;
using MediatR;
namespace ClassifiedAds.API.Features.DataImports.Update;

public class UpdateDataImportRequest : IRequest
{
    internal Guid DataImportId { get; set; }
    public ImportType Type { get; set; }
    public string ModifiedBy { get; set; }
}