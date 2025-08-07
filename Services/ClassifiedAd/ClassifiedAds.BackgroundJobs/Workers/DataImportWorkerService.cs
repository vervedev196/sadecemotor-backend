using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.BackgroundJobs.Workers.DataImportWorkers;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.DataImports;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class DataImportWorkerService(
    IDataImportRepository dataImportRepository,
    ApplicationDbContext context,
    IStorage storage,
    ILogger<DataImportWorkerService> logger) : IWorkerService
{
    public async Task Execute()
    {
        logger.LogInformation("DataImportWorkerService started working.");
        var dataImportSpecification = new GetWaitingDataImportsSpecification();
        var dataImports = dataImportRepository.GetAll(dataImportSpecification).ToList();

        logger.LogInformation("DataImportWorkerService: Found {0} data imports.", dataImports.Count);

        foreach (var dataImport in dataImports)
        {
            logger.LogInformation("DataImportWorkerService: Processing {0}", dataImport.FileName);

            dataImport.StartOperation("System");
            dataImportRepository.Update(dataImport);
            await dataImportRepository.SaveAsync();

            switch (dataImport.Type)
            {
                case ImportType.MotorcycleData:
                    var processor = new ProcessMotorcycleData(
                        dataImport.FileUrl.ToAbsoluteUrl(),
                        storage,
                        context
                    );
                    try
                    {
                        await processor.Execute();

                        dataImport.CompleteOperation(StatusType.Success, "Tamamlandı.", "System");
                        dataImportRepository.Update(dataImport);
                        await dataImportRepository.SaveAsync();

                        logger.LogInformation("DataImportWorkerService: Succeed {0}", dataImport.FileName);
                    }
                    catch (Exception e)
                    {
                        dataImport.CompleteOperation(StatusType.Failed, $"Başarısız. {e.Message}", "System");
                        dataImportRepository.Update(dataImport);
                        await dataImportRepository.SaveAsync();

                        logger.LogError("DataImportWorkerService: Failed {0}, With: {1}", dataImport.FileName,
                            e.Message);
                    }

                    break;
                default:
                    dataImport.CompleteOperation(StatusType.Failed, $"Başarısız. ImportType belirtilmedi", "System");
                    dataImportRepository.Update(dataImport);
                    await dataImportRepository.SaveAsync();

                    logger.LogError(
                        "DataImportWorkerService: Failed {0}, With: Operation failed. No ImportType Specified",
                        dataImport.FileName);
                    break;
            }
        }
    }
}