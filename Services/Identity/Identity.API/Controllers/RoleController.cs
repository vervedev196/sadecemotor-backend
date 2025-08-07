using Identity.API.Features.Roles.Assign;
using Identity.API.Features.Roles.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("roles")]
public class RoleController(ISender sender) : ControllerBase
{
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(Response<GetAllRolesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllRolesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType( StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AssignToRole(AssignRoleRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
}