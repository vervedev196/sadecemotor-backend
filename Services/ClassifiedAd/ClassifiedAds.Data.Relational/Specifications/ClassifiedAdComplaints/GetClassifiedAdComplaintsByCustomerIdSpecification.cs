using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;

public sealed class GetClassifiedAdComplaintsByCustomerIdSpecification : BaseSpecification<ClassifiedAdComplaint>
{
    public GetClassifiedAdComplaintsByCustomerIdSpecification(Guid customerId, params string[] includes)
    {
        Criteria = complaint => complaint.ClassifiedAd.CustomerId == customerId;

        ApplyNoTrack(true);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}