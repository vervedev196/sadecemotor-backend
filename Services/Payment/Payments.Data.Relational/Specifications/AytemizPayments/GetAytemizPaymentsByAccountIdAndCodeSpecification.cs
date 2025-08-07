using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.AytemizPayments;

public sealed class GetAytemizPaymentsByAccountIdAndCodeSpecification : BaseSpecification<AytemizPayment>
{
    public GetAytemizPaymentsByAccountIdAndCodeSpecification(Guid accountId, string paymentCode)
    {
        Criteria = PredicateBuilder.New<AytemizPayment>(true);

        Criteria = Criteria.And(ci => ci.AccountId == accountId);
        Criteria = Criteria.And(ci => ci.MobilePaymentCode == paymentCode);

        ApplyNoTrack(true);
    }
}