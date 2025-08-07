using Management.Data.ElasticSearch.Abstractions;
using Nest;

namespace Management.Data.ElasticSearch.Entities;

public class AuditLog : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [Keyword(Name = "action")] public string Action { get; set; }
    [PropertyName("description")] public string Description { get; set; }
    
    [Keyword(Name = "email")] public string Email { get; set; }
    [PropertyName("full_name")] public string FullName { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedUtc { get; set; }
}