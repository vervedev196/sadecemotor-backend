using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using Identity.Data.Relational.Specifications.Roles;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.GetRoles
{
    public class GetRolesRequestHandler(
        IRoleRepository roleRepository,
        IAccountRepository accountRepository,
        UserManager<Account> userManager) : IRequestHandler<GetRolesRequest, Response<List<GetRolesResponse>>>
    {
        public async Task<Response<List<GetRolesResponse>>> Handle(GetRolesRequest request,
            CancellationToken cancellationToken)
        {
            var rolesSpecification = new GetAllRolesSpecification();
            var roles = roleRepository.GetAll(rolesSpecification).ToList();

            var accountRoles = new List<string>();

            if (request.AccountId.HasValue)
            {
                var accountSpecification = new GetAccountByIdSpecification(request.AccountId.Value);
                var account = accountRepository.Get(accountSpecification);

                if (account == null)
                {
                    throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
                }

                var getRoles = await userManager.GetRolesAsync(account);
                if (getRoles.Any())
                {
                    accountRoles.AddRange(getRoles);
                }
            }

            var result = roles.Select(item => new GetRolesResponse()
            {
                Id = item.Id,
                Name = item.Name,
                UserInRole = item.Name != null && accountRoles.Contains(item.Name)
            }).ToList();

            var orderedResult = result
                .OrderByDescending(x => x.UserInRole)
                .ThenBy(x => x.Name)
                .ToList();

            var response = new Response<List<GetRolesResponse>>(orderedResult);

            return response;
        }
    }
}