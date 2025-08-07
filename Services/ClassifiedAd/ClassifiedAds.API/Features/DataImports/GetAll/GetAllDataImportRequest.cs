using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.GetAll;

public class GetAllDataImportRequest : IRequest<PagedResponse<GetAllDataImportResponse>>
{
    public string? SearchTerm { get; set; }
    public StatusType? Status { get; set; }
    public ImportType? Type { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}