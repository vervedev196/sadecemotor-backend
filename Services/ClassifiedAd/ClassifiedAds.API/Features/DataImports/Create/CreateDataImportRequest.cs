using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.Create;

public class CreateDataImportRequest : IRequest<Response<CreateDataImportResponse>>
{
    public IFormFile File { get; set; }
    public ImportType Type { get; set; }
    internal string CreatedBy { get; set; }
}