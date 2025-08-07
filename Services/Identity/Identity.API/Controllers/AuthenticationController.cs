using Identity.API.Features.Accounts.ConfirmPhoneNumber;
using Identity.API.Features.Accounts.RefreshAccountsData;
using Identity.API.Features.Accounts.RequestEmailVerification;
using Identity.API.Features.Accounts.RequestPhoneCode;
using Identity.API.Features.Accounts.VerifyEmail;
using Identity.API.Features.Authentication.BusinessRegister;
using Identity.API.Features.Authentication.Register;
using Identity.API.Features.Authentication.ConfirmAccount;
using Identity.API.Features.Authentication.ExternalRegister;
using Identity.API.Features.Authentication.RequestCode;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services.Eids;

namespace Identity.API.Controllers;

[ApiController, Route("authentication")]
public class AuthenticationController(ISender sender, IEidsClient eidsClient) : ControllerBase
{
    // ORTAK
    [HttpPost, Route("request_code")]
    [ProducesResponseType(typeof(RequestCodeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> RequestCode(RequestCodeRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterAccount(RegisterRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPost, Route("external_register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExternalLogin(ExternalRegisterRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpPost, Route("business_register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> BusinessRegisterAccount(BusinessRegisterRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("confirm_account")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ConfirmAccount(ConfirmAccountRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }
    
    [Obsolete]
    [HttpPost, Route("request_phone_code"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode(RequestPhoneCodeRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
    
    [Obsolete]
    [HttpPost, Route("confirm_phone_number"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode(ConfirmPhoneNumberRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpGet, Route("refresh_accounts_data")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RefreshAccountsData()
    {
        var request = new RefreshAccountsDataRequest();
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpPost, Route("request_email_verification"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode()
    {
        var request = new RequestEmailVerification
        {
            AccountId = User.GetUserId()
        };
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpPost, Route("verify_email"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RequestCode(VerifyEmailRequest verification)
    {
        await sender.Send(verification);
        return NoContent();
    }
}