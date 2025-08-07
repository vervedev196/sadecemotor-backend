using AutoMapper;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Claims;
using Identity.Data.Relational.Specifications.Roles;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.GetAllClaims
{
    public class GetAllClaimsRequestHandler(IClaimRepository claimRepository, IRoleRepository roleRepository, RoleManager<Role> roleManager, IMapper mapper)
        : IRequestHandler<GetAllClaimsRequest, Response<List<GetAllClaimsResponse>>>
    {
        public async Task<Response<List<GetAllClaimsResponse>>> Handle(GetAllClaimsRequest request,
            CancellationToken cancellationToken)
        {
            var roleSpecification = new GetRoleByIdSpecification(request.RoleId);
            var role = roleRepository.Get(roleSpecification);
            var roleClaims = await roleManager.GetClaimsAsync(role);

            var claimsSpecification = new GetAllClaimsSpecification();
            var claims = claimRepository.GetAll(claimsSpecification);

            var result = mapper.Map<List<GetAllClaimsResponse>>(claims);
            foreach (var claim in result)
            {
                claim.IsActive = roleClaims.Any(x => x.Type == claim.Name);
            }

            var orderedResult = result
                .OrderBy(x => x.Name)
                .ToList();

            var response = new Response<List<GetAllClaimsResponse>>(orderedResult);
            return response;
        }
    }
}