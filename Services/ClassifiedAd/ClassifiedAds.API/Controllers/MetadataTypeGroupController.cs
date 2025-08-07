using ClassifiedAds.API.Features.MetadataTypeGroups.Create;
using ClassifiedAds.API.Features.MetadataTypeGroups.Delete;
using ClassifiedAds.API.Features.MetadataTypeGroups.Search;
using ClassifiedAds.API.Features.MetadataTypeGroups.Update;
using ClassifiedAds.API.Features.MetadataValues.Delete;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("metadata_type_group")]
public class MetadataTypeGroupController(ISender sender) : ControllerBase
{
    // CMS
    [HttpGet, Route("search"), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<SearchMetadataTypeGroupResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByName([FromQuery] SearchMetadataTypeGroupRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateMetadataTypeGroupResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateMetadataTypeGroupRequest request)
    {
        var response = await sender.Send(request);
        return Created(String.Empty, response);
    }
    
    [HttpPut, Route("{metadataTypeGroupId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid metadataTypeGroupId, UpdateMetadataTypeGroupRequest request)
    {
        request.MetadataTypeGroupId = metadataTypeGroupId;
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpDelete, Route("{metadataTypeGroupId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid metadataTypeGroupId)
    {
        var request = new DeleteMetadataTypeGroupRequest(metadataTypeGroupId);
        await sender.Send(request);
        return NoContent();
    }
}