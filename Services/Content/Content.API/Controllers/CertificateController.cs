using Content.API.Features.Certificates.AccountCertificates;
using Content.API.Features.Certificates.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("certificate")]
public class CertificateController(ISender sender) : ControllerBase
{
    //CMS
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllCertificatesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCertificatesRequest request)
    {
        //role?
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("account_certificates"), Authorize]
    [ProducesResponseType(typeof(List<GetAccountCertificatesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountCertificates()
    {
        var request = new GetAccountCertificatesRequest(User.GetUserId());
        var response = await sender.Send(request);
        return Ok(response);
    }
}