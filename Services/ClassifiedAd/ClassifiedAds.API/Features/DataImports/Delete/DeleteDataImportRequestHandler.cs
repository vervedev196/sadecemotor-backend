using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using MediatR;

namespace ClassifiedAds.API.Features.DataImports.Delete;

public class DeleteDataImportRequestHandler(IDataImportRepository dataImportRepository) : IRequestHandler<DeleteDataImportRequest>
{
    public async Task Handle(DeleteDataImportRequest request, CancellationToken cancellationToken)
    {
        var dataImportSpecification = new GetDataImportByIdSpecification(request.Id);
        var dataImport = dataImportRepository.Get(dataImportSpecification);
        
        if (dataImport == null)
        {
            throw new DataImportNotFoundException(ErrorMessages.DataImportNotFound);
        }

        dataImport.Delete(request.DeletedBy);

        dataImportRepository.Update(dataImport);
        await dataImportRepository.SaveAsync(cancellationToken);
    }
}