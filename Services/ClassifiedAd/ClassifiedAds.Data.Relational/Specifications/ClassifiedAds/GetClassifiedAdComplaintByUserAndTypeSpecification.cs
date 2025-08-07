using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdComplaintByUserAndTypeSpecification : BaseSpecification<ClassifiedAdComplaint>
{
    public GetClassifiedAdComplaintByUserAndTypeSpecification(Guid classifiedAdId, int reasonTypeId, string createdBy, params string[] includes)
    {
        Criteria = complaint => complaint.ClassifiedAdId == classifiedAdId &&
                                complaint.ReasonTypeId == reasonTypeId &&
                                complaint.CreatedBy == createdBy;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}