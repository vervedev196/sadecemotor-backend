using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public sealed class GetMetadataFormByNameSpecification : BaseSpecification<MetadataForm>
{
    public GetMetadataFormByNameSpecification(Guid categoryId, MetadataFormType formType, string label, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId && 
                                   metadataForm.FormType == formType &&
                                   metadataForm.Label == label;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}