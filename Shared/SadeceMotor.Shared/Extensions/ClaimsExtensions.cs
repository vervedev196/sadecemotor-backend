using System.Security.Claims;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Extensions;

public static class ClaimsExtension
{
    public static string GetFullName(this ClaimsPrincipal principal)
    {
        var firstName = principal.FindFirst("first_name")?.Value;
        var lastName = principal.FindFirst("last_name")?.Value;
        var result = $"{firstName} {lastName}";
        return result;
    }
    
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var userId = principal.FindFirst("user_id")?.Value;
        var result =  string.IsNullOrWhiteSpace(userId) ? Guid.Empty : Guid.Parse(userId);
        return result;
    }
    
    public static string GetRoleName(this ClaimsPrincipal principal)
    {
        var roleName = principal.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
        return roleName;
    }
    
    public static string GetEmailAddress(this ClaimsPrincipal principal)
    {
        var email = principal.FindFirst("email")?.Value ?? string.Empty;
        return email;
    }
    
    public static AccountType? GetAccountType(this ClaimsPrincipal principal)
    {
        var type = principal.FindFirst("type")?.Value ?? null;
        if (type is null) return null;
        
        Enum.TryParse<AccountType>(type, out var result);
        return result;
    }
}