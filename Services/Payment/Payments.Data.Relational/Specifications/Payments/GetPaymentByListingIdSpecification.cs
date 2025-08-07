using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Specifications.Payments;

public sealed class GetPaymentByCartIdSpecification : BaseSpecification<Payment>
{
    public GetPaymentByCartIdSpecification(Guid cartId, TransactionType transactionType, params string[] includes)
    {
        Criteria = payment => payment.CartId == cartId &&
                              payment.TransactionType == transactionType;

        ApplyOrderByDescending(payment => payment.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}