using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Events.ElasticSearchReIndex;
using Social.API.Features.Events.Calendar;
using Social.API.Features.Events.Close;
using Social.API.Features.Events.CmsClose;
using Social.API.Features.Events.Complain;
using Social.API.Features.Events.Create;
using Social.API.Features.Events.CreateComment;
using Social.API.Features.Events.CreatePost;
using Social.API.Features.Events.DeleteEventImage;
using Social.API.Features.Events.DislikeComment;
using Social.API.Features.Events.DislikePost;
using Social.API.Features.Events.DismissMember;
using Social.API.Features.Events.GetAll;
using Social.API.Features.Events.GetAllMembers;
using Social.API.Features.Events.GetById;
using Social.API.Features.Events.GetComplainedEvents;
using Social.API.Features.Events.GetLikesById;
using Social.API.Features.Events.GetPopularEvents;
using Social.API.Features.Events.GetPostById;
using Social.API.Features.Events.GetPosts;
using Social.API.Features.Events.Join;
using Social.API.Features.Events.JoinedEvents;
using Social.API.Features.Events.Leave;
using Social.API.Features.Events.LikeComment;
using Social.API.Features.Events.LikePost;
using Social.API.Features.Events.MemberSearch;
using Social.API.Features.Events.MyEvents;
using Social.API.Features.Events.RemoveEventComment;
using Social.API.Features.Events.RemoveEventPost;
using Social.API.Features.Events.Search;
using Social.API.Features.Events.SearchEvents;
using Social.API.Features.Events.Share;
using Social.API.Features.Events.Update;
using Social.API.Features.Events.Upload;
using Social.Data.ElasticSearch.Enums;

namespace Social.API.Controllers;

[ApiController, Route("events")]
public class EventController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(EventFilterType filterType, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetAllEventsRequest(accountId, filterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("search_events"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchEvents(string? keyword, EventFilterType filterType, int pageIndex = 1,
        int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new SearchEventsRequest(accountId, keyword, filterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{eventId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetEventByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid eventId)
    {
        var request = new GetEventByIdRequest(User.GetUserId(), eventId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("search"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<SearchEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchEventRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("popular"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetPopularEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPopularEvents(EventSortType sortType, int pageIndex = 1, int pageSize = 10)
    {
        var request = new GetPopularEventsRequest
        {
            SortType = sortType,
            PageIndex = pageIndex,
            PageSize = pageSize,
            AccountId = User.GetUserId()
        };

        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(CreateEventRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpDelete, Route("{eventId:guid}/image"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(Guid eventId)
    {
        var accountId = User.GetUserId();
        var roleName = User.GetRoleName();
        var request = new DeleteEventImageRequest(accountId, eventId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("{eventId:guid}/members"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllEventMembersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllMembers(Guid eventId, int pageIndex = 1, int pageSize = 100)
    {
        var request = new GetAllEventMembersRequest(User.GetUserId(), eventId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{eventId:guid}/members_search/{keyword}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<EventMemberSearchResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchMembers(Guid eventId, string keyword)
    {
        var request = new EventMemberSearchRequest(User.GetUserId(), eventId, keyword);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("calendar"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<EventCalendarResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Calendar()
    {
        var accountId = User.GetUserId();
        var request = new EventCalendarRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("joined_events"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<JoinedEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> JoinedEvents(int pageIndex = 1, int pageSize = 10)
    {
        var request = new JoinedEventRequest(User.GetUserId(), pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("my_events"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<MyEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MyEvents(EventFilterType filter, int pageIndex = 1, int pageSize = 10)
    {
        var request = new MyEventsRequest(User.GetUserId(), filter, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{eventId:guid}/share"), Authorize]
    [ProducesResponseType(typeof(Response<ShareEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Share(Guid eventId, ShareEventRequest request)
    {
        request.EventId = eventId;
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("image"), Authorize]
    [ProducesResponseType(typeof(Response<UploadEventImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var accountId = User.GetUserId();
        var request = new UploadEventImageRequest(accountId, file);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{eventId:guid}/post"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetEventPostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEventPosts(Guid eventId, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetEventPostRequest(eventId, accountId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{eventId:guid}/post"), Authorize]
    [ProducesResponseType(typeof(Response<CreateEventPostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateEventPost(Guid eventId, CreateEventPostRequest request)
    {
        request.AccountId = User.GetUserId();
        request.EventId = eventId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{eventId:guid}/post/{eventPostId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetEventPostByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEventPosts(Guid eventId, Guid eventPostId)
    {
        var accountId = User.GetUserId();
        var request = new GetEventPostByIdRequest(accountId, eventId, eventPostId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpDelete, Route("{eventId:guid}/post/{eventPostId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(Guid eventId, Guid eventPostId)
    {
        var roleName = User.GetRoleName();
        var accountId = User.GetUserId();
        var request = new RemoveEventPostRequest(accountId, eventId, eventPostId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/post/{eventPostId:guid}/like"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LikeEventPost(Guid eventId, Guid eventPostId)
    {
        var accountId = User.GetUserId();
        var request = new LikeEventPostRequest(accountId, eventId, eventPostId);
        await sender.Send(request);
        return NoContent();
    }
    
    [HttpGet, Route("{eventId:guid}/post/{eventPostId:guid}/likes"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<GetEventLikesByEventIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLikesByEventId(Guid eventId, Guid eventPostId, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetEventLikesByEventIdRequest(accountId, eventId, eventPostId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid eventId, UpdateEventRequest request)
    {
        request.EventId = eventId;
        request.Role = User.GetRoleName();
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/post/{eventPostId:guid}/dislike"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DislikeEventPost(Guid eventId, Guid eventPostId)
    {
        var accountId = User.GetUserId();
        var request = new DislikeEventPostRequest(accountId, eventId, eventPostId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("{eventId:guid}/post/{eventPostId:guid}/comment"), Authorize]
    [ProducesResponseType(typeof(Response<CreateEventPostCommentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateEventPostComment(Guid eventId, Guid eventPostId,
        CreateEventPostCommentRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        request.EventId = eventId;
        request.EventPostId = eventPostId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/post/{eventPostId:guid}/comments/{commentId:guid}/like"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LikeEventPostComment(Guid eventId, Guid eventPostId, Guid commentId)
    {
        var request = new LikeEventPostCommentRequest(User.GetUserId(), eventId, eventPostId, commentId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/post/{eventPostId:guid}/comments/{commentId:guid}/dislike"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DislikeEventPostComment(Guid eventId, Guid eventPostId, Guid commentId)
    {
        var request = new DislikeEventPostCommentRequest(User.GetUserId(), eventId, eventPostId, commentId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{eventId:guid}/post/{eventPostId:guid}/comment/{commentId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveComment(Guid eventId, Guid eventPostId, Guid commentId)
    {
        var roleName = User.GetRoleName();
        var accountId = User.GetUserId();
        var request = new RemoveEventCommentRequest(accountId, eventId, eventPostId, commentId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/join"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> JoinEvent(Guid eventId)
    {
        var request = new JoinEventRequest(User.GetUserId(), eventId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/leave"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LeaveEvent(Guid eventId)
    {
        var request = new LeaveEventRequest(User.GetUserId(), eventId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{eventId:guid}/dismiss/{accountId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DismissAccount(Guid eventId, Guid accountId)
    {
        var request = new DismissMemberFromEventRequest(User.GetUserId(), eventId, accountId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("{eventId:guid}/complain"), Authorize]
    [ProducesResponseType(typeof(Response<ComplainEventResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Complain(Guid eventId, ComplainEventRequest request)
    {
        request.AccountId = User.GetUserId();
        request.EventId = eventId;
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("/complained-events"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplainedEvents(int pageIndex, int pageSize)
    {
        var request = new GetComplainedEventsRequest(null, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("/complained-events/{eventId:guid}"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedEventsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplainedEvents(Guid eventId, int pageIndex, int pageSize)
    {
        var request = new GetComplainedEventsRequest(eventId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpPut, Route("{eventId:guid}/close"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CloseEvent(Guid eventId, CloseEventRequest request)
    {
        request.EventId = eventId;
        request.AccountId = User.GetUserId();
        request.DeletedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPut, Route("{eventId:guid}/cms-close"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CloseCmsEvent(Guid eventId, CmsCloseEventRequest request)
    {
        request.EventId = eventId;
        request.Role = User.GetRoleName();
        request.DeletedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("es/re-index")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReIndex()
    {
        var request = new ElasticSearchReIndexRequest();
        await sender.Send(request);
        return NoContent();
    }
}