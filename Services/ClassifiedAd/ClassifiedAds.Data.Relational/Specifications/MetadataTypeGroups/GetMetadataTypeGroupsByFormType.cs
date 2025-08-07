using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;

public class GetMetadataTypeGroupsByFormType : BaseSpecification<MetadataTypeGroup>
{
    public GetMetadataTypeGroupsByFormType(CategoryType categoryType, MetadataFormType metadataFormType, params string[] includes)
    {
        Criteria = group => group.MetadataTypes.Any(type => type.Category.CategoryType == categoryType && type.MetadataForms.Any(form => form.FormType == metadataFormType));
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}