using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.NotAllowedUserNames
{
    public class GetNotAllowedUserNamesSpecification : BaseSpecification<NotAllowedUserName>
    {
        public GetNotAllowedUserNamesSpecification(params string[] includes)
        {
            Criteria = PredicateBuilder.New<NotAllowedUserName>(true);

            ApplyNoTrack(true);

            foreach (var include in includes)
            {
                AddInclude(include);
            }
        }
    }
}
