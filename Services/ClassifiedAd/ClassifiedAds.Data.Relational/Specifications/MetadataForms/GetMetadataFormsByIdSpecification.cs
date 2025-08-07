using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataForms;

public class GetMetadataFormsByIdSpecification : BaseSpecification<MetadataForm>
{
    public GetMetadataFormsByIdSpecification(Guid metadataFormId, params string[] includes)
    {
        Criteria = metadataForm => metadataForm.MetadataFormId == metadataFormId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}