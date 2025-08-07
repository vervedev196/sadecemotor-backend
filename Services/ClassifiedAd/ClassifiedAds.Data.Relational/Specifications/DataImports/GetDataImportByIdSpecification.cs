using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.DataImports;

public sealed class GetDataImportByIdSpecification : BaseSpecification<DataImport>
{
    public GetDataImportByIdSpecification(Guid id, params string[] includes)
    {
        Criteria = dataImport => dataImport.Id == id;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}