using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;

public sealed class GetClassifiedAdEditByIdSpecification : BaseSpecification<ClassifiedAdEdit>
{
    public GetClassifiedAdEditByIdSpecification(Guid classifiedAdEditId, params string[] includes)
    {
        Criteria = edit => edit.ClassifiedAdEditId == classifiedAdEditId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetClassifiedAdEditByIdSpecification(Guid classifiedAdEditId, ClassifiedAdChangeStatusType statusType,params string[] includes)
    {
        Criteria = edit => edit.ClassifiedAdEditId == classifiedAdEditId && edit.ChangeStatusType == statusType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}