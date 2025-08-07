using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Entities;

public class CartItem : Entity
{
    public Guid CartItemId { get; protected set; }
    public Guid CartId { get; protected set; }
    public Guid ItemId { get; protected set; }
    public Guid? ItemProductId { get; protected set; }
    public string ItemName { get; protected set; }
    public int Quantity { get; protected set; }
    public decimal Amount { get; protected set; }
    public string Currency { get; protected set; }
    
    public Cart Cart { get; protected set; }
    
    private CartItem()
    {
    }
    
    public CartItem(Guid cartId, Guid itemId, Guid? itemProductId, string itemName, int quantity, decimal amount, string currency)
    {
        CartItemId = Guid.NewGuid();
        CartId = cartId;
        ItemId = itemId;
        ItemProductId = itemProductId;
        ItemName = itemName;
        Quantity = quantity;
        Amount = amount;
        Currency = currency;
        
        CreatedBy = "System";
        CreatedUtc = DateTime.UtcNow;
    }
}