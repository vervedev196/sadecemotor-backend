using ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Create;
using ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.GetById;
using ClassifiedAds.API.Features.MotorcycleMetadataTypeValues.Update;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("motorcycle-metadata")]
public class MotorcycleMetadataTypeValuesController(ISender sender) : ControllerBase
{
    [HttpPost, Route("{motorcycleId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(Guid motorcycleId, CreateMotorcycleMetadataTypeValuesRequest request)
    {
        request.MotorcycleId = motorcycleId;
        request.CreatedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
}