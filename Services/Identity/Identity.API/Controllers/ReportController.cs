using Identity.API.Features.Report.GenderTypeReport;
using Identity.API.Features.Reports.GetAcceleratePackageCountByAccountType;
using Identity.API.Features.Reports.GetActivePassiveAccountByDate;
using Identity.API.Features.Reports.GetActivePassiveCountByAccountType;
using Identity.API.Features.Reports.GetActivePassiveCountByGender;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("report"), Authorize]
public class ReportController(ISender sender) : ControllerBase
{
    [HttpGet, Route("gender-account-type")]
    [ProducesResponseType(typeof(Response<List<GetReportByGenderAndAccountTypeResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePassiveAcceleratePackageGroupByDate()
    {
        var request = new GetReportByGenderAndAccountTypeRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("accelerate-by-account-type")]
    [ProducesResponseType(typeof(Response<GetAcceleratePackageCountByAccountTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAcceleratePackageCountByAccountType()
    {
        var request = new GetAcceleratePackageCountByAccountTypeRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("active-passive-by-account-type")]
    [ProducesResponseType(typeof(Response<GetActivePassiveCountByAccountTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePassiveCountByAccountType()
    {
        var request = new GetActivePassiveCountByAccountTypeRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("active-passive-by-gender")]
    [ProducesResponseType(typeof(Response<GetActivePassiveCountByGenderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePassiveCountByGender()
    {
        var request = new GetActivePassiveCountByGenderRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("active-passive-by-date")]
    [ProducesResponseType(typeof(Response<GetActivePassiveAccountByDateResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePassiveCountByDate(DateTime startDate, DateTime endDate)
    {
        var request = new GetActivePassiveAccountByDateRequest(startDate, endDate);
        var response = await sender.Send(request);
        return Ok(response);
    }
}