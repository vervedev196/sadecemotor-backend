using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.GetById;

public class GetDataImportByIdRequestHandler(IDataImportRepository dataImportRepository, IMapper mapper) : IRequestHandler<GetDataImportByIdRequest, Response<GetDataImportByIdResponse>>
{
    public Task<Response<GetDataImportByIdResponse>> Handle(GetDataImportByIdRequest request, CancellationToken cancellationToken)
    {
        var getDataImportByIdSpecification = new GetDataImportByIdSpecification(request.Id);
        var dataImport = dataImportRepository.Get(getDataImportByIdSpecification);

        if (dataImport == null)
        {
            throw new DataImportNotFoundException(ErrorMessages.DataImportNotFound);
        }

        var result = mapper.Map<GetDataImportByIdResponse>(dataImport);
        var response = new Response<GetDataImportByIdResponse>(result);

        return Task.FromResult(response);
    }
}