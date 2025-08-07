using Payments.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Entities;

public class PaymentConfig : Entity
{
    public Guid PaymentConfigId { get; protected set; }
    public PaymentConfigType PaymentConfigType { get; protected set; }
    public string Value { get; protected set; }

    private PaymentConfig() { }
    
    public PaymentConfig(PaymentConfigType paymentConfigType, string value)
    {
        PaymentConfigId = Guid.NewGuid();
        PaymentConfigType = paymentConfigType;
        Value = value;
        
        CreatedBy = "System";
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void UpdateValue(string value, string modifiedBy)
    {
        Value = value;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}