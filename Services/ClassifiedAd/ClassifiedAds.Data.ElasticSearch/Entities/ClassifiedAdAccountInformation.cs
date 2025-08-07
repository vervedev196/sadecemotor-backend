using ClassifiedAds.Data.ElasticSearch.Abstractions;
using Nest;

namespace ClassifiedAds.Data.ElasticSearch.Entities;

public class ClassifiedAdAccountInformation : BaseEntity<Guid>
{
    [Text(Name = "first_name")] public string FirstName { get; set; }
    [Text(Name = "last_name")] public string LastName { get; set; }
    [Text(Name = "email")] public string Email { get; set; }
}