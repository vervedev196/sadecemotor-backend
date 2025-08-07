using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.Payments;

public sealed class GetPaymentsByAccountIdSpecification : BaseSpecification<Payment>
{
    public GetPaymentsByAccountIdSpecification(Guid accountId, DateTime minDate, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = payment => payment.CustomerId == accountId &&
                              payment.CreatedUtc >= minDate && payment.Completed;

        ApplyOrderByDescending(payment => payment.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}