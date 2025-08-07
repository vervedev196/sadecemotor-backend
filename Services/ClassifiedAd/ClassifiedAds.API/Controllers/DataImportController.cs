using ClassifiedAds.API.Features.DataImports.Create;
using ClassifiedAds.API.Features.DataImports.Delete;
using ClassifiedAds.API.Features.DataImports.GetAll;
using ClassifiedAds.API.Features.DataImports.UploadImages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("data-imports")]
public class DataImportController(ISender sender) : ControllerBase
{
    // CSM Data import ekle
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(MassTransit.Response<CreateDataImportResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> ImportData([FromForm] CreateDataImportRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CSM Data import sil
    [HttpDelete, Route("{dataImportId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid dataImportId)
    {
        var deletedBy = User.GetUserId().ToString();
        var request = new DeleteDataImportRequest(dataImportId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }
    
    // CSM Data import listele
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllDataImportResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllDataImportRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("upload-media"), Authorize]
    [ProducesResponseType(typeof(UploadImagesDataImportResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> UploadMediaFiles(UploadImagesDataImportRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
}