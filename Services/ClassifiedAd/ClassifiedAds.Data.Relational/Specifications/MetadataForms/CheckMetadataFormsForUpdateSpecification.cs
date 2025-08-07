using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public class CheckMetadataFormsForUpdateSpecification : BaseSpecification<MetadataForm>
{
    public CheckMetadataFormsForUpdateSpecification(Guid metadataFormId, Guid categoryId, MetadataFormType formType,
        string label, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.CategoryId == categoryId &&
                                   metadataForm.FormType == formType &&
                                   metadataForm.Label == label &&
                                   metadataForm.MetadataFormId != metadataFormId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}