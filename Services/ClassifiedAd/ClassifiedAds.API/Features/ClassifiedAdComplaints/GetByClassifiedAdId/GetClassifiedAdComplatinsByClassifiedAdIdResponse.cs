using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;

public class GetClassifiedAdComplatinsByClassifiedAdIdResponse
{
    public Guid Id { get; set; }
    public string Reason { get; set; }
    public ClassifiedAdComplainStatusType Status { get; set; }
    public int ReasonTypeId { get; set; }
    public DateTime ComplaintDate { get; set; }
}