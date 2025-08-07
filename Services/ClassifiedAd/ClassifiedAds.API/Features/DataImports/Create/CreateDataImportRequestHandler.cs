using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.DataImports.Create;

public class CreateDataImportRequestHandler(
    IDataImportRepository dataImportRepository,
    IStorage storage,
    IMapper mapper)
    : IRequestHandler<CreateDataImportRequest, Response<CreateDataImportResponse>>
{
    public async Task<Response<CreateDataImportResponse>> Handle(CreateDataImportRequest request,
        CancellationToken cancellationToken)
    {
        var dataImportSpecification = new GetDataImportByNameSpecification(request.File.FileName);
        var dataImport = dataImportRepository.Get(dataImportSpecification);
        if (dataImport != null)
        {
            throw new DataImportFileNameAlreadyExistException(ErrorMessages.DataImportFileNameAlreadyExist);
        }

        var fileName = Path.GetFileNameWithoutExtension(request.File.FileName);
        var ext = Path.GetExtension(request.File.FileName);
        if (ext is not (".xlsx" or ".xls"))
        {
            throw new DataImportInvalidFileExtensionException(ErrorMessages.InvalidFileExtension);
        }

        var fileUrl = await storage.UploadFileAsync(
            "classifieds-service/data-import",
            fileName,
            request.File);

        dataImport = new DataImport(fileUrl, request.Type, request.File.FileName, request.CreatedBy);
        dataImportRepository.Add(dataImport);
        await dataImportRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateDataImportResponse>(dataImport);
        var response = new Response<CreateDataImportResponse>(result);
        return response;
    }
}