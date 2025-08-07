using ClassifiedAds.API.Features.MetadataValues.Create;
using ClassifiedAds.API.Features.MetadataValues.Delete;
using ClassifiedAds.API.Features.MetadataValues.GetById;
using ClassifiedAds.API.Features.MetadataValues.GetByMetadataTypeId;
using ClassifiedAds.API.Features.MetadataValues.Search;
using ClassifiedAds.API.Features.MetadataValues.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("metadata_values")]
public class MetadataValueController(ISender sender) : ControllerBase
{
    [HttpGet, Route("{metadataTypeId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetMetadataValueByMetadataTypeIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllByMetadataTypeId(Guid metadataTypeId)
    {
        var request = new GetMetadataValueByMetadataTypeIdRequest(metadataTypeId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchMetadataValueResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllByMetadataTypeId([FromQuery]SearchMetadataValueRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("{metadataValueId:guid}/detail"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetMetadataValueByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid metadataValueId)
    {
        var request = new GetMetadataValueByIdRequest(metadataValueId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateMetadataValueResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateMetadataValueRequest request)
    {
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { metadataValueId = response.Data?.Id }, response);
    }
    
    [HttpPut, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(UpdateMetadataValueRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpDelete, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(DeleteMetadataValueRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
}