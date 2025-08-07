using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.CmsManagements.UserAddRoles
{
    public class UserAddRolesRequestHandler(IAccountRepository accountRepository, UserManager<Account> userManager, RoleManager<Role> roleManager) : IRequestHandler<UserAddRolesRequest>
    {
        public async Task Handle(UserAddRolesRequest request, CancellationToken cancellationToken)
        {
            var accountSpecification = new GetAccountByIdSpecification(request.UserId);
            var account = accountRepository.Get(accountSpecification);

            if (account == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }

            var accountRoles = await userManager.GetRolesAsync(account);

            //eklenecek roller
            foreach (var item in request.Roles)
            {
                var role = await roleManager.FindByIdAsync(item.ToString());
                if (role == null)
                {
                    throw new RoleNotFoundException(ErrorMessages.RoleNotFound);
                }

                if (!accountRoles.Contains(role.Name))
                {
                    var result = await userManager.AddToRoleAsync(account, role.Name);
                    if (result.Errors.Any())
                    {
                        throw new IdentityResultException(result.Errors.Select(p => p.Description));
                    }
                }
            }

            //kaldırılacak roller
            foreach (var item in accountRoles)
            {
                var role = await roleManager.FindByNameAsync(item);
                if (role == null)
                {
                    throw new RoleNotFoundException(ErrorMessages.RoleNotFound);
                }

                if (!request.Roles.Contains(role.Id))
                {
                    var result = await userManager.RemoveFromRoleAsync(account, role.Name);
                    if (result.Errors.Any())
                    {
                        throw new IdentityResultException(result.Errors.Select(p => p.Description));
                    }
                }
            }
        }
    }
}