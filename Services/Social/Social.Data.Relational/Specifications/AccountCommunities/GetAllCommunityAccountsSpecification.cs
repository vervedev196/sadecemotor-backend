using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.AccountCommunities;

public sealed class GetAllCommunityAccountsSpecification : BaseSpecification<AccountCommunity>
{
    public GetAllCommunityAccountsSpecification(Guid communityId, int pageIndex = 1, int pageSize = 10, params string[] includes)
    {
        Criteria = accountCommunity => accountCommunity.CommunityId == communityId;
        
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAllCommunityAccountsSpecification(Guid communityId, CommunityAcceptanceType status, int pageIndex = 1, int pageSize = 10, params string[] includes)
    {
        Criteria = accountCommunity => accountCommunity.CommunityId == communityId &&
                                       accountCommunity.AcceptanceStatus == status;
        
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}