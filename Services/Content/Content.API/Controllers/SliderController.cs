using Content.API.Enums;
using Content.API.Features.Sliders.Create;
using Content.API.Features.Sliders.Delete;
using Content.API.Features.Sliders.GetAllSliderByPosition;
using Content.API.Features.Sliders.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("slider")]
public class SliderController(ISender sender) : ControllerBase
{
    // FE
    [HttpGet, Route(""), AllowAnonymous]
    [OutputCache(Duration = 300, VaryByQueryKeys = new[] { "sliderPosition" })]
    [ProducesResponseType(typeof(Response<GetAllSliderByPositionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(SliderPosition sliderPosition)
    {
        var request = new GetAllSliderByPositionRequest(sliderPosition);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CMS
    [HttpGet, Route("by-position"), Authorize]
    [ProducesResponseType(typeof(Response<GetAllSliderByPositionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCms(SliderPosition sliderPosition)
    {
        var request = new GetAllSliderByPositionRequest(sliderPosition);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CMS
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateSliderResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateSliderRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetAll), response);
    }
    
    // CMS
    [HttpDelete, Route("{sliderId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid sliderId)
    {
        var request = new DeleteSliderRequest(sliderId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }
    
    // CMS
    [HttpPut, Route("{sliderId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid sliderId, [FromForm] UpdateSliderRequest request)
    {
        request.SliderId = sliderId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
}