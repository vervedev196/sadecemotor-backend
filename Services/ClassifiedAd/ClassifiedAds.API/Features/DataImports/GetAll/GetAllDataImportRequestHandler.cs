using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.GetAll;

public class GetAllDataImportRequestHandler(IDataImportRepository dataImportRepository, IMapper mapper) : IRequestHandler<GetAllDataImportRequest, PagedResponse<GetAllDataImportResponse>>
{
    public Task<PagedResponse<GetAllDataImportResponse>> Handle(GetAllDataImportRequest request, CancellationToken cancellationToken)
    {
        var getAllDataImportSpecification = new GetAllDataImportSpecification(
            request.SearchTerm, 
            request.Status, 
            request.Type, 
            request.PageIndex - 1, request.PageSize);

        var dataImportModels = dataImportRepository.GetAll(getAllDataImportSpecification);
        var totalCount = dataImportRepository.Count(getAllDataImportSpecification);
        var result = mapper.Map<List<GetAllDataImportResponse>>(dataImportModels);
        var response = new PagedResponse<GetAllDataImportResponse>(result, totalCount, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}