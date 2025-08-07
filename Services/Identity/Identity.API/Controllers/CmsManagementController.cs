using Identity.API.Features.CmsManagements.CreateClaims;
using Identity.API.Features.CmsManagements.CreateRole;
using Identity.API.Features.CmsManagements.GetAllClaims;
using Identity.API.Features.CmsManagements.GetRoles;
using Identity.API.Features.CmsManagements.InsiderOTP;
using Identity.API.Features.CmsManagements.RoleUpdateClaim;
using Identity.API.Features.CmsManagements.UpdateAllClaims;
using Identity.API.Features.CmsManagements.UserAddRoles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers
{
    [ApiController, Route("cms-management")]
    public class CmsManagementController(ISender sender) : ControllerBase
    {
        [HttpGet, Route("roles"), Authorize]
        [ProducesResponseType(typeof(Response<List<GetRolesResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllRoles([FromQuery] Guid? accountId)
        {
            var request = new GetRolesRequest();
            request.AccountId = accountId;
            request.UserId = User.GetUserId();
            var response = await sender.Send(request);
            return Ok(response);
        }

        [HttpGet, Route("claims/{roleId:guid}"), Authorize]
        [ProducesResponseType(typeof(Response<List<GetAllClaimsResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllClaims(Guid roleId)
        {
            var request = new GetAllClaimsRequest();
            request.RoleId = roleId;
            request.UserId = User.GetUserId();
            var response = await sender.Send(request);
            return Ok(response);
        }

        [HttpGet, Route("update-claims"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UpdateClaims()
        {
            var request = new UpdateAllClaimsRequest();
            request.UserId = User.GetUserId();
            await sender.Send(request);
            return NoContent();
        }

        [HttpPost, Route("role-update-claim"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> RoleUpdateClaim(RoleUpdateClaimRequest request)
        {
            await sender.Send(request);
            return NoContent();
        }

        [HttpPost, Route("role"), Authorize]
        [ProducesResponseType(typeof(Response<CreateRoleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateRole(CreateRoleRequest request)
        {
            request.UserId = User.GetUserId();
            var response = await sender.Send(request);
            return Ok(response);
        }

        [HttpPost, Route("claim"), Authorize]
        [ProducesResponseType(typeof(Response<CreateClaimsResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateClaim(CreateClaimsRequest request)
        {
            request.UserId = User.GetUserId();
            var response = await sender.Send(request);
            return Ok(response);
        }

        [HttpPost, Route("user-add-roles"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> UserAddRoles(UserAddRolesRequest request)
        {
            await sender.Send(request);
            return NoContent();
        }

        [HttpGet, Route("insider-otp"), Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> InsiderOTP()
        {
            var request = new InsiderOTPRequest();
            await sender.Send(request);
            return NoContent();
        }
    }
}
