using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.Payments;

public sealed class GetPaymentByTransactionIdSpecification : BaseSpecification<Payment>
{
    public GetPaymentByTransactionIdSpecification(Guid transactionId, params string[] includes)
    {
        Criteria = payment => payment.TransactionId == transactionId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetPaymentByIdSpecification : BaseSpecification<Payment>
{
    public GetPaymentByIdSpecification(Guid paymentId, params string[] includes)
    {
        Criteria = payment => payment.PaymentId == paymentId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}