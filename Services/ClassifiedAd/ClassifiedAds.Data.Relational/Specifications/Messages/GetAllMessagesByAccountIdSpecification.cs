using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Messages;

public sealed class GetAllMessagesByAccountIdSpecification : BaseSpecification<Message>
{
    public GetAllMessagesByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = message => message.SenderId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}