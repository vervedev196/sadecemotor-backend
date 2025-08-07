using Content.API.Enums;
using Content.API.Features.Agreements.Create;
using Content.API.Features.Agreements.GetAll;
using Content.API.Features.AgreementTypes.GetAll;
using Content.API.Features.AgreementVersions.Create;
using Content.API.Features.AgreementVersions.Get;
using Content.API.Features.AgreementVersions.GetAll;
using Content.API.Features.AgreementVersions.GetAllDocuments;
using Content.API.Features.AgreementVersions.GetLastVersionByType;
using Content.API.Features.AgreementVersions.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("agreements")]
public class AgreementController(ISender sender) : ControllerBase
{
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllAgreementsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllAgreementsRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<CreateAgreementResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateAgreementRequest request)
    {
        request.CreatedBy = "ali"; //User.GetEmailAddress();
        var response = await sender.Send(request);
        return NoContent(); //CreatedAtAction(nameof(GetById), new { brandId = response.Data.Id }, response);
    }

    [HttpPost, Route("version"), Authorize]
    [ProducesResponseType(typeof(Response<CreateAgreementVersionResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateVersion(CreateAgreementVersionRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return NoContent(); //CreatedAtAction(nameof(GetById), new { brandId = response.Data.Id }, response);
    }

    [HttpPut, Route("version/{agreementVersionId}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateVersion(Guid agreementVersionId, UpdateAgreementVersionRequest request)
    {
        request.AgreementVersionId = agreementVersionId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("{agreementId}/version"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllAgreementsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAgreementVersions(Guid agreementId)
    {
        var request = new GetAllAgreementVersionsRequest();
        request.AgreementId = agreementId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{agreementId}/version/{agreementVersionId}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllAgreementsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAgreementVersions(Guid agreementId, Guid agreementVersionId)
    {
        var request = new GetAgreementVersionRequest();
        request.AgreementVersionId = agreementVersionId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("active"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllAgreementsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAgreementVersions([FromQuery] GetLastVersionByTypeAgreementVersionRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Sözleşmeler
    [HttpGet, Route("versions")]
    [ProducesResponseType(typeof(PagedResponse<GetAllAgreementDocumentsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAgreementDocuments(AgreementStatusType? status, int pageIndex, int pageSize)
    {
        var request = new GetAllAgreementDocumentsRequest(status, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("version/{agreementVersionId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAgreementVersionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAgreementVersion(Guid agreementVersionId)
    {
        var request = new GetAgreementVersionRequest();
        request.AgreementVersionId = agreementVersionId;
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("types")]
    [ProducesResponseType(typeof(Response<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAgreementTypes()
    {
        var request = new GetAgreementTypesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
}