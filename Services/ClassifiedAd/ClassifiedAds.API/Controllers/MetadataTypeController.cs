using ClassifiedAds.API.Features.MetadataTypes.Create;
using ClassifiedAds.API.Features.MetadataTypes.GetAll;
using ClassifiedAds.API.Features.MetadataTypes.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("metadata_types")]
public class MetadataTypeController(ISender sender) : ControllerBase
{
    [HttpGet, Route("{metadataTypeId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetMetadataTypeByIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid metadataTypeId)
    {
        var request = new GetMetadataTypeByIdRequest(metadataTypeId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CMS
    [HttpGet, Route("search"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetMetadataTypeByIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromQuery] GetAllMetadataTypesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateMetadataTypeResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateMetadataTypeRequest request)
    {
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { metadataTypeId = response.Data?.Id }, response);
    }
}