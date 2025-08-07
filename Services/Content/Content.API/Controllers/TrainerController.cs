using Content.API.Features.Trainers.Create;
using Content.API.Features.Trainers.DeleteImage;
using Content.API.Features.Trainers.GetAll;
using Content.API.Features.Trainers.GetById;
using Content.API.Features.Trainers.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("trainer")]
public class TrainerController(ISender sender) : ControllerBase
{
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateTrainerResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateTrainerRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { trainerId = response.Data?.Id }, response);
    }

    [HttpPut, Route("{trainerId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(Guid trainerId, [FromForm] UpdateTrainerRequest request)
    {
        request.ModifiedBy = User.GetUserId().ToString();
        request.TrainerId = trainerId;
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("{trainerId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetTrainerByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid trainerId)
    {
        var request = new GetTrainerByIdRequest(trainerId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllTrainersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(int pageIndex, int pageSize)
    {
        var request = new GetAllTrainersRequest(pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpDelete, Route("image/{trainerId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid trainerId)
    {
        var request = new DeleteTrainerImageRequest(trainerId,User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }
}