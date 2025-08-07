using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Roles.Assign;

public class AssignRoleRequestHandler(UserManager<Account> userManager, RoleManager<Role> roleManager) : IRequestHandler<AssignRoleRequest>
{
    public async Task Handle(AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        
        var role = await roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role == null)
        {
            throw new RoleNotFoundException(ErrorMessages.RoleNotFound);
        }
        
        var result = await userManager.AddToRoleAsync(account, role.Name);
        
        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }
    }
}