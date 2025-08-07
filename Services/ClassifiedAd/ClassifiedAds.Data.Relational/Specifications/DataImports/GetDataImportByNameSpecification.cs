using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.DataImports;

public sealed class GetDataImportByNameSpecification : BaseSpecification<DataImport>
{
    public GetDataImportByNameSpecification(string fileName, params string[] includes)
    {
        Criteria = dataImport => dataImport.FileName == fileName;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}