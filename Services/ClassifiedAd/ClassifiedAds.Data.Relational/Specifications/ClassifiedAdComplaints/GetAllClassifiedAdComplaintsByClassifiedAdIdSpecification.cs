using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;

public sealed class GetAllClassifiedAdComplaintsByClassifiedAdIdSpecification : BaseSpecification<ClassifiedAdComplaint>
{
    public GetAllClassifiedAdComplaintsByClassifiedAdIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = complaint => complaint.ClassifiedAdId == classifiedAdId;

        ApplyNoTrack(true);
        ApplyOrderByDescending(p => p.CreatedUtc);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}