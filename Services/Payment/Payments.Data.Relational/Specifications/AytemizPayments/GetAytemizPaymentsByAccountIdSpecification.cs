using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.AytemizPayments;

public sealed class GetAytemizPaymentsByAccountIdSpecification : BaseSpecification<AytemizPayment>
{
    public GetAytemizPaymentsByAccountIdSpecification(Guid accountId)
    {
        Criteria = PredicateBuilder.New<AytemizPayment>(true);

        Criteria = Criteria.And(ci => ci.AccountId == accountId);

        ApplyOrderByDescending(payment => payment.CreatedUtc);
        ApplyNoTrack(true);
    }
}