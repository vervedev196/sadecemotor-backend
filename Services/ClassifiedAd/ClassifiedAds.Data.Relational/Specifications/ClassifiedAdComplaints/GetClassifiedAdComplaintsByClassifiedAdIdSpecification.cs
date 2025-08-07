using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;

public sealed class GetClassifiedAdComplaintsByClassifiedAdIdSpecification : BaseSpecification<ClassifiedAdComplaint>
{
    public GetClassifiedAdComplaintsByClassifiedAdIdSpecification(Guid classifiedAdId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = complaint => complaint.ClassifiedAdId == classifiedAdId;

        ApplyNoTrack(true);
        ApplyOrderByDescending(p => p.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}