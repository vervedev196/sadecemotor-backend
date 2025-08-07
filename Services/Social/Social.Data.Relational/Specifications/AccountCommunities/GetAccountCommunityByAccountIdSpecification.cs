using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Specifications.AccountCommunities;

public sealed class GetAccountCommunityByAccountIdSpecification : BaseSpecification<AccountCommunity>
{
    public GetAccountCommunityByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = community => community.AccountId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}