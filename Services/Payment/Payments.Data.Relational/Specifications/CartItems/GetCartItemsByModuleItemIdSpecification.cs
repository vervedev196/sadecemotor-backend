using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.CartItems;

public sealed class GetCartItemsByModuleItemIdSpecification : BaseSpecification<CartItem>
{
    public GetCartItemsByModuleItemIdSpecification(List<Guid>? cartIds, List<Guid> productTypeIds, params string[] includes)
    {
        Criteria = PredicateBuilder.New<CartItem>(true);
        
        Criteria = Criteria.And(ci => ci.ItemProductId != null && productTypeIds.Contains(ci.ItemProductId.Value));
        if (cartIds != null)
        {
            Criteria = Criteria.And(ci => cartIds.Contains(ci.CartId));
        }
        
        ApplyOrderByDescending(payment => payment.CreatedUtc);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}