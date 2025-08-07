using Identity.API.Features.AccountPackages.Create;
using Identity.API.Features.AccountPackages.Delete;
using Identity.API.Features.BusinessAccounts.Approve;
using Identity.API.Features.BusinessAccounts.DeleteStoreLogo;
using Identity.API.Features.BusinessAccounts.DeleteTaxCertificate;
using Identity.API.Features.BusinessAccounts.Delete;
using Identity.API.Features.BusinessAccounts.Get;
using Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;
using Identity.API.Features.BusinessAccounts.GetById;
using Identity.API.Features.BusinessAccounts.SetStatus;
using Identity.API.Features.BusinessAccounts.UpdateBusinessAccount;
using Identity.API.Features.BusinessAccounts.UpdateBusinessInfo;
using Identity.API.Features.BusinessAccounts.UpdateStoreInfo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("businnes-accounts"), Authorize]
public class BusinessAccountController(ISender sender) : ControllerBase
{
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(Response<GetBusinessAccountResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var accountId = User.GetUserId();
        var request = new GetBusinessAccountRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Bussiness kullanıcılar Search
    [HttpGet, Route("search")]
    [ProducesResponseType(typeof(PagedResponse<GetBusinessAccountsBySearchTermResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string searchTerm, int pageIndex = 1, int pageSize = 10)
    {
        var request = new GetBusinessAccountsBySearchTermRequest(searchTerm, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("package")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Package(CreateAccountPackageRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpDelete, Route("package")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Package(DeleteAccountPackageRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("store-info")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> StoreInfo([FromForm] UpdateStoreInfoRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("business-info")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> BusinessInfo([FromForm] UpdateBusinessInfoRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("{accountId:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Status(Guid accountId, SetBusinessAccountStatusRequest request)
    {
        request.AccountId = accountId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPut, Route("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateBusinessAccount(Guid accountId, [FromForm] UpdateBusinessAccountRequest request)
    {
        request.AccountId = accountId;
        request.Role = User.GetRoleName();
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("{accountId:guid}")]
    [ProducesResponseType(typeof(Response<GetBusinessAccountByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid accountId)
    {
        var request = new GetBusinessAccountByIdRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPut, Route("approve/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Approve(Guid accountId)
    {
        var request = new ApproveBusinessAccountRequest(accountId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("tax-certificate/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteTaxCertificate(Guid accountId)
    {
        await sender.Send(new DeleteTaxCertificateRequest(accountId, User.GetUserId().ToString()));
        return NoContent();
    }

    // CMS
    [HttpDelete, Route("store-logo/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteStoreLogo(Guid accountId)
    {
        await sender.Send(new DeleteStoreLogoRequest(accountId, User.GetUserId().ToString()));
        return NoContent();
    }

    [HttpDelete, Route("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid accountId, DeleteBusinessAccountRequest request)
    {
        request.AccountId = accountId;
        request.DeletedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}