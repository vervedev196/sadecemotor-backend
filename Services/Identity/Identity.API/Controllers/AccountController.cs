using Identity.API.Features.Accounts.ChangeEmail;
using Identity.API.Features.Accounts.ChangeEmailConfirmConfirm;
using Identity.API.Features.Accounts.ChangeName;
using Identity.API.Features.Accounts.ChangeProfileCoverImage;
using Identity.API.Features.Accounts.ChangeProfileImage;
using Identity.API.Features.Accounts.Delete;
using Identity.API.Features.Accounts.GetAll;
using Identity.API.Features.Accounts.GetById;
using Identity.API.Features.Accounts.GetProfileById;
using Identity.API.Features.Accounts.Lock;
using Identity.API.Features.Accounts.Unlock;
using Identity.API.Features.Accounts.ConfirmPhoneNumber;
using Identity.API.Features.Accounts.DeleteAccountCoverImage;
using Identity.API.Features.Accounts.DeleteAccountProfileImage;
using Identity.API.Features.Accounts.DeleteProfileCoverImage;
using Identity.API.Features.Accounts.DeleteProfileImage;
using Identity.API.Features.Accounts.FeedAccountElasticSearchData;
using Identity.API.Features.Accounts.GetMultipleAccountByIds;
using Identity.API.Features.Accounts.RequestPhoneCode;
using Identity.API.Features.Accounts.Search;
using Identity.API.Features.Accounts.UpdateAccount;
using Identity.Data.ElasticSearch.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Identity.API.Controllers;

[ApiController, Route("accounts"), Authorize]
public class AccountController(ISender sender) : ControllerBase
{
    [HttpGet, Route("")]
    [ProducesResponseType(typeof(PagedResponse<GetAllAccountsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string searchTerm, ElasticOrderType filterOrderType, int pageIndex = 1,
        int pageSize = 10)
    {
        var request = new GetAllAccountsRequest(searchTerm, filterOrderType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("{accountId:guid}")]
    [ProducesResponseType(typeof(Response<GetAccountByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid accountId)
    {
        var request = new GetAccountByIdRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpPut, Route("{accountId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateAccount(Guid accountId, UpdateAccountRequest request)
    {
        request.Id = accountId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid accountId, [FromQuery] string? reason)
    {
        var request = new DeleteAccountRequest(accountId, reason, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpGet, Route("profile/{accountId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetProfileByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfileById(Guid accountId, Guid? classifiedAdId)
    {
        var request = new GetProfileByIdRequest(accountId, classifiedAdId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("profile/me")]
    [ProducesResponseType(typeof(Response<GetAccountByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProfileMe()
    {
        var accountId = User.GetUserId();
        var request = new GetAccountByIdRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("profile/{accountId:guid}/change_name")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeName(Guid accountId, ChangeNameRequest request)
    {
        request.AccountId = accountId;
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("profile/change_email_request")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeEmail(ChangeEmailRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("profile/change_email_confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeEmail(ChangeEmailConfirmRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("profile/change_profile_image")]
    [ProducesResponseType(typeof(Response<ChangeProfileImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeProfileImage([FromForm] ChangeProfileImageRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpDelete, Route("profile/delete_profile_image")]
    [ProducesResponseType(typeof(Response<ChangeProfileImageResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteProfileImage()
    {
        await sender.Send(new DeleteProfileImageRequest(User.GetUserId()));
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("profile/change_profile_cover_image")]
    [ProducesResponseType(typeof(Response<ChangeProfileCoverImageResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeProfileCoverImage([FromForm] ChangeProfileCoverImageRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpDelete, Route("profile/delete_profile_cover_image")]
    [ProducesResponseType(typeof(Response<ChangeProfileImageResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteProfileCoverImage()
    {
        await sender.Send(new DeleteProfileCoverImageRequest(User.GetUserId()));
        return NoContent();
    }

    [HttpPost, Route("lock/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Lock(Guid accountId, AccountLockRequest request)
    {
        request.AccountId = accountId;
        await sender.Send(request);
        return NoContent();
    }

    [HttpPost, Route("unlock/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Unlock(Guid accountId)
    {
        var request = new AccountUnlockRequest(accountId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("request_phone_code"), Authorize]
    [ProducesResponseType(typeof(Response<RequestPhoneCodeResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode(RequestPhoneCodeRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("confirm_phone_number"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode(ConfirmPhoneNumberRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPost, Route("search")]
    [ProducesResponseType(typeof(PagedResponse<SearchAccountsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchAccountsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpDelete, Route("delete_profile_image/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAccountProfileImage(Guid accountId)
    {
        await sender.Send(new DeleteAccountProfileImageRequest(accountId, User.GetUserId().ToString()));
        return NoContent();
    }

    [HttpDelete, Route("delete_cover_image/{accountId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAccountCoverImage(Guid accountId)
    {
        await sender.Send(new DeleteAccountCoverImageRequest(accountId, User.GetUserId().ToString()));
        return NoContent();
    }
    
    [HttpGet, Route("feed-es")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> FeedEs()
    {
        await sender.Send(new FeedAccountElasticSearchDataRequest());
        return NoContent();
    }
    
    // Al-Sat Requirement
    [HttpPost, Route("get_multiple_accounts")]
    [ProducesResponseType(typeof(Response<List<GetMultipleAccountByIdsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMultipleAccountByIds(GetMultipleAccountByIdsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
}