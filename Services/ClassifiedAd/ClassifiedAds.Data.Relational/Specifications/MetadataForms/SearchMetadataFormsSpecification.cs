using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public sealed class SearchMetadataFormsSpecification : BaseSpecification<MetadataForm>
{
    public SearchMetadataFormsSpecification(Guid? categoryId, Guid? metadataTypeId, MetadataFormType? formType,
        int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<MetadataForm>(true);
        
        if (categoryId.HasValue)
        {
            Criteria = Criteria.And(metadataForm => metadataForm.CategoryId == categoryId);
        }
        
        if (metadataTypeId.HasValue)
        {
            Criteria = Criteria.And(metadataForm => metadataForm.MetadataTypeId == metadataTypeId);
        }
        
        if (formType.HasValue)
        {
            Criteria = Criteria.And(metadataForm => metadataForm.FormType == formType);
        }

        ApplyOrderBy(form => form.Label);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}