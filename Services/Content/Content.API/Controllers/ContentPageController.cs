using Content.API.Enums;
using Content.API.Features.ContentPages.Create;
using Content.API.Features.ContentPages.Get;
using Content.API.Features.ContentPages.GetActive;
using Content.API.Features.ContentPages.GetAll;
using Content.API.Features.ContentPages.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("content-page")]
public class ContentPageController(ISender sender) : ControllerBase
{
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateContentPageRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpPut, Route("{contentPageId:Guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid contentPageId, UpdateContentPageRequest request)
    {
        request.ContentPageId = contentPageId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS İçerik Sayfaları (AboutUs)
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetContentPageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(int pageIndex, int pageSize)
    {
        var request = new GetAllContentPageRequest(pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{contentPageId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(GetContentPageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid contentPageId)
    {
        var request = new GetContentPageRequest(contentPageId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("active"), AllowAnonymous]
    [ProducesResponseType(typeof(GetActiveContentPageResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActive(ContentPageType pageType)
    {
        var request = new GetActiveContentPageRequest(pageType);
        var response = await sender.Send(request);
        return Ok(response);
    }
}