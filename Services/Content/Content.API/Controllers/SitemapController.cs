using Content.API.Features.Sitemaps.Get;
using Content.API.Features.Sitemaps.GetImages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("sitemap")]
public class SitemapController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetSitemapDataResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetSitemapDataRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("images"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetSitemapDataResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetImages([FromQuery] GetImagesSitemapDataRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
}