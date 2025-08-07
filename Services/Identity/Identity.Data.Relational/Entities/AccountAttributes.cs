using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountAttributes : IEntity
{
    public Guid AccountAttributeId { get; set; }
    public int AccountCustomerId { get; set; }
    public Guid AccountId { get; protected set; }
    public AccountAttributeScopes Scope { get; protected set; }
    public string Key { get; protected set; }
    public string ValueType { get; protected set; }
    public string Value { get; protected set; }
    
    public virtual Account Account { get; protected set; }

    private AccountAttributes()
    {
        
    }
    
    public AccountAttributes(AccountAttributeScopes scope, Guid accountId, string key, string valueType, string value)
    {
        AccountId = accountId;
        Scope = scope;
        Key = key;
        ValueType = valueType;
        Value = value;
    }

    public void SetValue(string value)
    {
        Value = value;
    }
    
    
}