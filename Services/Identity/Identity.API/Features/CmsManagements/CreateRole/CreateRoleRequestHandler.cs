using AutoMapper;
using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.CreateRole
{
    public class CreateRoleRequestHandler(RoleManager<Role> roleManager, IClaimRepository claimRepository, IMapper mapper) : IRequestHandler<CreateRoleRequest, Response<CreateRoleResponse>>
    {
        public async Task<Response<CreateRoleResponse>> Handle(CreateRoleRequest request,
            CancellationToken cancellationToken)
        {
            var findRoleByName = await roleManager.FindByNameAsync(request.Name);
            if(findRoleByName != null)
            {
                throw new RoleAlreadyExistException(ErrorMessages.RoleExist);
            }

            var createRole = await roleManager.CreateAsync(new Role() {  Name = request.Name });

            if (!createRole.Succeeded)
            {
                throw new RoleNotCreatedException(ErrorMessages.RoleNotCreated);
            }

            var getRole = await roleManager.FindByNameAsync(request.Name);

            if(getRole == null)
            {
                throw new RoleNotFoundException(ErrorMessages.RoleNotFound);
            }

            var result = new CreateRoleResponse() { Id = getRole.Id };
            var response = new Response<CreateRoleResponse>(result);
            return response;
        }
    }
}
