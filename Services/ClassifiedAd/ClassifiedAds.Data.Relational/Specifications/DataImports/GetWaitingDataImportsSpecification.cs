using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.DataImports;

public class GetWaitingDataImportsSpecification : BaseSpecification<DataImport>
{
    public GetWaitingDataImportsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<DataImport>(true);

        Criteria = Criteria.And(x => x.Status == StatusType.Waiting);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}