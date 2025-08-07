using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public sealed class GetMetadataFormsByCategoryIdSpecification : BaseSpecification<MetadataForm>
{
    public GetMetadataFormsByCategoryIdSpecification(Guid categoryId, List<MetadataFormType> types,
        params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId && types.Contains(metadataForm.FormType);

        ApplyOrderBy(form => form.Order);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetMetadataFormsByCategoryIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId;

        ApplyOrderBy(form => form.Order);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetMetadataFormsByCategoryIdSpecification(Guid categoryId, MetadataFormType formType,
        params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId &&
                                   metadataForm.FormType == formType;

        ApplyOrderBy(form => form.Order);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetMetadataFormsByCategoryIdSpecification(Guid categoryId, bool filterable, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId && metadataForm.Filterable == filterable;

        ApplyOrderBy(form => form.Order);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}