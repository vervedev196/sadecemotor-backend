using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.GetById;

public class GetDataImportByIdRequest(Guid dataImportId) : IRequest<Response<GetDataImportByIdResponse>>
{
    public Guid Id { get; set; } = dataImportId;
}