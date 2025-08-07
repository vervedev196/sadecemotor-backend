using Content.API.Enums;
using Content.API.Features.Persons.GetAll;
using Content.API.Features.Sliders.GetAllSliderByPosition;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("person")]
public class PersonController(ISender sender) : ControllerBase
{
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllPersonsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string? searchTerm, int pageIndex, int pageSize)
    {
        var request = new GetAllPersonsRequest(searchTerm, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
}