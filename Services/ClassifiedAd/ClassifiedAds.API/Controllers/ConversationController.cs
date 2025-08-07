using ClassifiedAds.API.Features.Conversations.Complain;
using ClassifiedAds.API.Features.Conversations.DeleteForOneAccount;
using ClassifiedAds.API.Features.Conversations.Get;
using ClassifiedAds.API.Features.Conversations.GetAll;
using ClassifiedAds.API.Features.Conversations.GetMessages;
using ClassifiedAds.API.Features.Conversations.SendMessage;
using ClassifiedAds.API.Features.Conversations.StartConversation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("conversations")]
public class ConversationController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(List<GetAllConversationsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var accountId = User.GetUserId();
        var request = new GetAllConversationsRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
   
    // ORTAK
    [HttpGet, Route("{conversationId:guid}"), Authorize]
    [ProducesResponseType(typeof(GetConversationResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid conversationId)
    {
        var accountId = User.GetUserId();
        var request = new GetConversationRequest(conversationId, accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpDelete, Route("{conversationId:guid}"), Authorize]
    [ProducesResponseType(typeof(GetConversationResponse), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid conversationId)
    {
        var accountId = User.GetUserId();
        var request = new DeleteForOneAccountRequest(accountId, conversationId);
        await sender.Send(request);
        return NoContent();
    }
    
    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<StartConversationResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> StartConversation(StartConversationRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetMessages), new { conversationId = response.Data.ConversationId }, response);
    }
   
    // ORTAK
    [HttpGet, Route("{conversationId:guid}/messages"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetMessageByConversationIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMessages(Guid conversationId, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetMessageByConversationIdRequest(accountId, conversationId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
   // ORTAK 
    [HttpPost, Route("{conversationId:guid}/send"), Authorize]
    [ProducesResponseType(typeof(Response<SendMessageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Send(Guid conversationId, SendMessageRequest request)
    {
       request.SenderId = User.GetUserId();
       request.ConversationId = conversationId;
       var response = await sender.Send(request);
       return Ok(response);
    }
    
    // ORTAK
    [HttpPut, Route("{conversationId:guid}/complain"), Authorize]
    [ProducesResponseType(typeof(Response<SendMessageResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Complain(Guid conversationId, ConversationComplainRequest request)
    {
        request.ConversationId = conversationId;
        request.ComplainerId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
}