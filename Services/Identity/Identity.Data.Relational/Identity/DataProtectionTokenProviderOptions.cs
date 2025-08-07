namespace Identity.Data.Relational.Identity;

public class DataProtectionTokenProviderOptions
{
    public string Name { get; set; } = "DataProtectorTokenProvider";
    public TimeSpan TokenLifespan { get; set; } 
}