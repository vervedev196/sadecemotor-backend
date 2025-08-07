using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;
using SadeceMotor.Shared.Models;

namespace Payments.API.Controllers;

[ApiController, Route("cms-payments")]
public class CmsPaymentsController(ISender sender) : ControllerBase
{
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetPaymentsBySearchAndFilterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll( [FromQuery] GetPaymentsBySearchAndFilterRequest request)
    {
        //var roleName = User.GetRoleName();
        var response = await sender.Send(request);
        return Ok(response);
    }
}