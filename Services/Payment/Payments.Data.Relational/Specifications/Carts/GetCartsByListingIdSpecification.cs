using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.Carts;

public sealed class GetCartsByListingIdSpecification : BaseSpecification<Cart>
{
    public GetCartsByListingIdSpecification(Guid listingId, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Cart>(true);
        
        Criteria = Criteria.And(ci => ci.ModuleItemId == listingId);
        
        ApplyOrderByDescending(payment => payment.CreatedUtc);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}