using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using MediatR;

namespace ClassifiedAds.API.Features.DataImports.Update;

public class UpdateDataImportRequestHandler(IDataImportRepository dataImportRepository)
    : IRequestHandler<UpdateDataImportRequest>
{
    public async Task Handle(UpdateDataImportRequest request, CancellationToken cancellationToken)
    {
        var dataImportSpecification = new GetDataImportByIdSpecification(request.DataImportId);
        var dataImport = dataImportRepository.Get(dataImportSpecification);

        if (dataImport == null)
        {
            throw new DataImportNotFoundException(ErrorMessages.DataImportNotFound);
        }

        dataImport.UpdateImportType(request.Type, request.ModifiedBy);

        dataImportRepository.Update(dataImport);
        await dataImportRepository.SaveAsync(cancellationToken);
    }
}