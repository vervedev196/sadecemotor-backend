using Social.Data.Relational.Enums;

namespace Social.API.Features.Communities.GetComplainedCommunities;

public class GetComplainedCommunitiesResponse
{
    public Guid Id { get; set; }
    public string Reason { get; set; }
    public DateTime ComplaintDate { get; set; }
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public ComplainStatusType Status { get; set; }

    public GetComplainedCommunitiesResponseCommunity Community { get; set; }
}

public class GetComplainedCommunitiesResponseCommunity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
