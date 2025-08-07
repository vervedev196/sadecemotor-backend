using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.DataImports;

public sealed class GetAllDataImportSpecification : BaseSpecification<DataImport>
{
    public GetAllDataImportSpecification(
        string? searchTerm,
        StatusType? statusType,
        ImportType? importType,
        int pageIndex,
        int pageSize,
        params string[] includes)
    {
        Criteria = PredicateBuilder.New<DataImport>(true);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(dataImport =>
                EF.Functions.ILike(dataImport.FileName, $"%{searchTerm}%"));
        }

        if (statusType.HasValue)
        {
            Criteria = Criteria.And(dataImport => dataImport.Status == statusType.Value);
        }

        if (importType.HasValue)
        {
            Criteria = Criteria.And(dataImport => dataImport.Type == importType.Value);
        }

        ApplyNoTrack(true);
        ApplyOrderByDescending(dataImport => dataImport.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}