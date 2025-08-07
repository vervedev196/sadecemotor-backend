using Content.API.Features.CourseAccounts.ActivateCourseAccountPayment;
using Content.API.Features.CourseAccounts.CreateForPayment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("course-account")]
public class CourseAccountController(ISender sender) : ControllerBase
{
    // Payment Service
    [HttpPost, Route("start-payment"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<CreateCourseAccountForPaymentRequest>), StatusCodes.Status200OK)]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> CreateCourseAccountForPayment(CreateCourseAccountForPaymentRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // Payment Service
    [HttpPost, Route("activate-payment"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<CreateCourseAccountForPaymentRequest>), StatusCodes.Status200OK)]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ActivateCourseAccountPayment(ActivateCourseAccountPaymentRequest request)
    {
        await sender.Send(request);
        return Ok();
    }
}