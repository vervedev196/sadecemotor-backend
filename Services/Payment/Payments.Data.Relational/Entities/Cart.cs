using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Entities;

public class Cart : Entity
{
    public Guid CartId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public TransactionType TransactionType { get; protected set; }
    public Guid ModuleItemId { get; protected set; }
    public decimal Amount { get; protected set; }
    public string Currency { get; protected set; }
    
    public virtual ICollection<CartItem> CartItems { get; protected set; }
    
    private Cart()
    {
    }
    
    public Cart(Guid cartId, Guid accountId, TransactionType transactionType, Guid moduleItemId, decimal amount, string currency)
    {
        CartId = cartId;
        AccountId = accountId;
        TransactionType = transactionType;
        ModuleItemId = moduleItemId;
        Amount = amount;
        Currency = currency;
        
        CreatedBy = "System";
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void UpdateAmount(decimal amount)
    {
        Amount = amount;
        ModifiedBy = "System";
        ModifiedUtc = DateTime.UtcNow;
    }
}