using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Claims;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Claim = System.Security.Claims.Claim;

namespace Identity.API.Features.CmsManagements.RoleUpdateClaim;

public class RoleUpdateClaimRequestHandler(IClaimRepository claimRepository, RoleManager<Role> roleManager)
    : IRequestHandler<RoleUpdateClaimRequest>
{
    public async Task Handle(RoleUpdateClaimRequest request,
        CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role == null)
        {
            throw new RoleNotFoundException(ErrorMessages.RoleNotFound);
        }
        
        var roleClaims = await roleManager.GetClaimsAsync(role);
        var claimSpecification = new GetClaimByIdSpecification(request.ClaimId);
        var claim = claimRepository.Get(claimSpecification);
        if (claim == null)
        {
            throw new ClaimNotFoundException(ErrorMessages.ClaimNotFound);
        }

        if (!request.IsRemoved)
        {
            if (!roleClaims.Any(x => x.Type == claim.Name && x.Value == claim.Value))
            {
                await roleManager.AddClaimAsync(role, new Claim(claim.Name, claim.Value));
            }   
        }
        else
        {
            if (roleClaims.Any(x => x.Type == claim.Name && x.Value == claim.Value))
            {
                await roleManager.RemoveClaimAsync(role, new Claim(claim.Name, claim.Value));
            }   
        }
    }
}