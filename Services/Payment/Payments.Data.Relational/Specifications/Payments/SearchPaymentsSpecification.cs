using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Specifications.Payments;

public sealed class SearchPaymentsSpecification : BaseSpecification<Payment>
{
    public SearchPaymentsSpecification(List<Guid>? accountIds, List<Guid>? cartIds, TransactionType? transactionType, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Payment>(true);

        if (cartIds != null)
        {
            Criteria = Criteria.And(payment => cartIds.Contains(payment.CartId));
        }
        
        if (accountIds != null)
        {
            Criteria = Criteria.And(payment => accountIds.Contains(payment.CustomerId));
        }
        
        if (startDate != null)
        {
            Criteria = Criteria.And(payment => payment.CreatedUtc >= startDate);
        }
        
        if (endDate != null)
        {
            Criteria = Criteria.And(payment => payment.CreatedUtc <= endDate);
        }

        if (transactionType.HasValue)
        {
            Criteria = Criteria.And(payment => payment.TransactionType == transactionType);
        }
        
        ApplyOrderByDescending(payment => payment.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}