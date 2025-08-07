using LinqKit;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Specifications.PaymentConfigs;

public sealed class GetAllPaymentConfigsSpecification : BaseSpecification<PaymentConfig>
{
    public GetAllPaymentConfigsSpecification()
    {
        Criteria = PredicateBuilder.New<PaymentConfig>(true);
    }
}