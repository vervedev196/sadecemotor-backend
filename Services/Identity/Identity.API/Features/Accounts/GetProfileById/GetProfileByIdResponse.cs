using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.GetProfileById;

public class GetProfileByIdResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ProfileCoverImageUrl { get; set; }
    public string? PhoneNumber { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public GetProfileByIdLocation Location { get; set; }
    public string? LandPhone { get; set; }
    public string? StoreName { get; set; }
    public string? CommercialTitle { get; set; }
    public string? StoreLogoUrl { get; set; }
}

public class GetProfileByIdLocation
{
    public string City { get; set; }
    public string Town { get; set; }
}