using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using LinqKit;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Services;

public class ProfileService(UserManager<Account> userManager, RoleManager<Role> roleManager) : IProfileService
{
    public async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        var subjectId = Guid.Parse(context.Subject.GetSubjectId());
        var account = await userManager.FindByIdAsync(subjectId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var roles = await userManager.GetRolesAsync(account);
        var claims = new List<System.Security.Claims.Claim>
        {
            new("first_name", account.FirstName),
            new("last_name", account.LastName),
            new("email", account.Email),
            new("user_id", account.Id.ToString()),
            new("role", string.Join(",", roles))
        };
        
        if (context.Client.ClientId == "management")
        {
            foreach (var roleName in roles)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role == null) continue;
                
                var roleClaims = await roleManager.GetClaimsAsync(role);
                roleClaims.ForEach(f => claims.Add(f));
            }
        }

        if(context.Client.ClientId != "external-api")
        {
            claims.Add(new("type", account.AccountType.ToString()));
        }
        
        context.IssuedClaims = claims;
    }

    public async Task IsActiveAsync(IsActiveContext context)
    {
        var subjectId = Guid.Parse(context.Subject.GetSubjectId());
        var account = await userManager.FindByIdAsync(subjectId.ToString());
        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(subjectId.ToString());
        }

        context.IsActive = account is { LockoutEnd: null };
    }
}