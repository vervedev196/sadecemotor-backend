namespace Management.API.Features.Audits.GetAll;

public class GetAllAuditLogsResponse
{
    public Guid AccountId { get; set; }
    public string Action { get; set; }
    public string Description { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public DateTime CreatedUtc { get; set; }
}