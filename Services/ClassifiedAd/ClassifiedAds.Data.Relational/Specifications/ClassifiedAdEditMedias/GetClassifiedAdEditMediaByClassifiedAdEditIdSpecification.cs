using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEditMedias;

public class GetClassifiedAdEditMediaByClassifiedAdEditIdSpecification : BaseSpecification<ClassifiedAdEditMedia>
{
    public GetClassifiedAdEditMediaByClassifiedAdEditIdSpecification(Guid classifiedAdEditId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdEditId == classifiedAdEditId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public class GetClassifiedAdEditMediaByIdSpecification : BaseSpecification<ClassifiedAdEditMedia>
{
    public GetClassifiedAdEditMediaByIdSpecification(Guid mediaId, Guid classifiedAdEditId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdMediaId == mediaId && ad.ClassifiedAdEditId == classifiedAdEditId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}
public class GetClassifiedAdEditMediaByClassifiedAdMediaIdSpecification : BaseSpecification<ClassifiedAdEditMedia>
{
    public GetClassifiedAdEditMediaByClassifiedAdMediaIdSpecification(Guid classifiedAdMediaId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdMediaId == classifiedAdMediaId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}