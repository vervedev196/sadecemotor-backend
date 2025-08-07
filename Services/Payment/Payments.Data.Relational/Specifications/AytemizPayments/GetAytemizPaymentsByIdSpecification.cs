using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.AytemizPayments;

public sealed class GetAytemizPaymentsByIdSpecification : BaseSpecification<AytemizPayment>
{
    public GetAytemizPaymentsByIdSpecification(Guid id)
    {
        Criteria = PredicateBuilder.New<AytemizPayment>(true);

        Criteria = Criteria.And(ci => ci.AytemizPaymentId == id);
        ApplyNoTrack(true);
    }
}