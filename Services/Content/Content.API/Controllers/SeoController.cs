using Content.API.Enums;
using Content.API.Features.Seos.GetByTypeAndSlug;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("seo")]
public class SeoController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetSeoDataByTypeAndSlugResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByTypeAndSlug(SeoDataType dataType, string slug)
    {
        var request = new GetSeoDataByTypeAndSlugRequest(dataType, slug);
        var response = await sender.Send(request);
        return Ok(response);
    }
}