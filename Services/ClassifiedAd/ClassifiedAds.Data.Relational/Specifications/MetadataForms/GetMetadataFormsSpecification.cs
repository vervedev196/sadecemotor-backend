using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public sealed class GetMetadataFormsSpecification : BaseSpecification<MetadataForm>
{
    public GetMetadataFormsSpecification(CategoryType categoryType, MetadataFormType formType, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.Category.CategoryType == categoryType &&
                                   metadataForm.FormType == formType;
        
        ApplyOrderBy(form => form.Order);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetMetadataFormsSpecification(Guid metadataTypeId, MetadataFormType formType, params string[] includes)
    {
        Criteria = metadataForm => 
            metadataForm.MetadataTypeId == metadataTypeId && 
            metadataForm.FormType == formType;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}