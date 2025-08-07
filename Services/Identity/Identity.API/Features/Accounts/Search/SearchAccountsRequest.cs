using Identity.Data.ElasticSearch.Entities;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.Search;

public class SearchAccountsRequest() : IRequest<PagedResponse<SearchAccountsResponse>>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public string SearchTerm { get; set; }
    public ElasticAccountType? AccountType { get; set; }
    public ElasticAccountStatusType? AccountStatus { get; set; }
    public ElasticGenderType? Gender { get; set; }
    public List<ElasticAccountPackageType>? AccountPackages { get; set; }
    public List<ElasticAcceleratePlace>? AcceleratePlaces { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}