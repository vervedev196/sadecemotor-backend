using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Communities.Accept;
using Social.API.Features.Communities.ChangeCoverLocation;
using Social.API.Features.Communities.ChangeDescription;
using Social.API.Features.Communities.ChangeProfileImage;
using Social.API.Features.Communities.Close;
using Social.API.Features.Communities.CmsClose;
using Social.API.Features.Communities.Complain;
using Social.API.Features.Communities.Create;
using Social.API.Features.Communities.CreatePost;
using Social.API.Features.Communities.Dashboard;
using Social.API.Features.Communities.DeleteComment;
using Social.API.Features.Communities.DeletePost;
using Social.API.Features.Communities.ElasticSearchReIndex;
using Social.API.Features.Communities.GetAll;
using Social.API.Features.Communities.GetAllMembers;
using Social.API.Features.Communities.GetAllWithSearch;
using Social.API.Features.Communities.GetById;
using Social.API.Features.Communities.GetCommunitiesByAccountId;
using Social.API.Features.Communities.GetCommunityFeed;
using Social.API.Features.Communities.GetComplainedCommunities;
using Social.API.Features.Communities.GetMyCommunities;
using Social.API.Features.Communities.Join;
using Social.API.Features.Communities.KickMember;
using Social.API.Features.Communities.Leave;
using Social.API.Features.Communities.MemberSearch;
using Social.API.Features.Communities.PendingJoinRequests;
using Social.API.Features.Communities.Recommended;
using Social.API.Features.Communities.Reject;
using Social.API.Features.Communities.RemoveImage;
using Social.API.Features.Communities.SearchCommunity;
using Social.API.Features.Communities.SearchMyCommunity;
using Social.API.Features.Communities.Update;
using Social.API.Features.Communities.UploadImage;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Enums;
using Social.Data.Relational.Enums;

namespace Social.API.Controllers;

[ApiController, Route("communities")]
public class CommunitiesController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllCommunitiesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CommunityListType listType, int pageIndex = 1, int pageSize = 14)
    {
        var accountId = User.GetUserId();
        var request = new GetAllCommunitiesRequest(accountId, listType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Dashboard
    [HttpGet, Route("dashboard"), Authorize]
    [ProducesResponseType(typeof(Response<GetDashboardResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard()
    {
        var request = new GetDashboardRequest(User.GetRoleName());
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Topluluk Search
    [HttpPost, Route("filter"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllCommunitiesWithSearchResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Filter([FromQuery] GetAllCommunitiesWithSearchRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{communityId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetCommunityByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid communityId)
    {
        var accountId = User.GetUserId();
        var request = new GetCommunityByIdRequest(accountId, communityId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{communityId:guid}/members_search/{keyword}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<CommunityMemberSearchResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MemberSearch(Guid communityId, string keyword)
    {
        var request = new CommunityMemberSearchRequest(User.GetUserId(), communityId, keyword);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("search"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllCommunitiesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchCommunityRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateCommunityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(CreateCommunityRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("account-communities/{accountId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<GetCommunitiesByAccountIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCommunitiesByAccountId(Guid accountId)
    {
        var request = new GetCommunitiesByAccountIdRequest(User.GetUserId(), accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("recommended"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<RecommendedCommunityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Recommended(CommunityListType listType, Guid? communityId, int pageIndex = 1, int pageSize = 14)
    {
        var request = new RecommendedCommunityRequest(User.GetUserId(), communityId, listType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{communityId:guid}/feed"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetCommunityFeedResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeed(Guid communityId, ElasticPostFilterType postType, ElasticCommunityFeedSortType sortType, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var roleName = User.GetRoleName();
        var request = new GetCommunityFeedRequest(communityId, accountId, roleName, postType, sortType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("{communityId:guid}/post"), Authorize]
    [ProducesResponseType(typeof(Response<CreateCommunityPostResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreatePost(Guid communityId, CreateCommunityPostRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CreatedBy = User.GetFullName();
        request.CommunityId = communityId;

        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpDelete, Route("{communityId:guid}/post/{postId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeletePost(Guid communityId, Guid postId)
    {
        var roleName = User.GetRoleName();
        var request = new DeleteCommunityPostRequest(User.GetUserId(), communityId, postId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{communityId:guid}/post/{postId:guid}/comment/{commentId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteComment(Guid communityId, Guid postId, Guid commentId)
    {
        var roleName = User.GetRoleName();
        var request = new DeleteCommentRequest(User.GetUserId(), communityId, postId, commentId, roleName);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/change_description"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeDescription(Guid communityId, ChangeDescriptionRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CommunityId = communityId;
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("images"), Authorize]
    [ProducesResponseType(typeof(Response<UploadCommunityImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        var request = new UploadCommunityImageRequest(file);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("my_communities"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetMyCommunitiesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyCommunities(bool includePending = false, CommunityListType communityListType = CommunityListType.All, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetMyCommunitiesRequest(accountId, communityListType, includePending, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPost, Route("my_communities/search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchMyCommunityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchMyCommunities(SearchMyCommunityRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{communityId:guid}/members"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllCommunityMembersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllMembers(Guid communityId, int pageIndex = 1, int pageSize = 100)
    {
        var request = new GetAllCommunityMembersRequest(User.GetUserId(), communityId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/members/{kickAccountId:guid}/kick"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> KickMember(Guid communityId, Guid kickAccountId)
    {
        var accountId = User.GetUserId();
        var request = new KickMemberRequest(accountId, communityId, kickAccountId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("{communityId:guid}/pending_join_requests"), Authorize]
    [ProducesResponseType(typeof(Response<List<PendingJoinResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingJoinRequests(Guid communityId)
    {
        var accountId = User.GetUserId();
        var request = new PendingJoinRequest(communityId, accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/join"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Join(Guid communityId)
    {
        var request = new JoinCommunityRequest
        {
            AccountId = User.GetUserId(),
            CommunityId = communityId,
        };
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/accept/{accountId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Accept(Guid communityId, Guid accountId)
    {
        var request = new AcceptJoinCommunityRequest
        {
            AccountId = User.GetUserId(),
            AcceptAccountId = accountId,
            CommunityId = communityId
        };
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/reject/{accountId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Reject(Guid communityId, Guid accountId)
    {
        var request = new RejectJoinCommunityRequest
        {
            AccountId = User.GetUserId(),
            RejectAccountId = accountId,
            CommunityId = communityId
        };

        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/leave"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Leave(Guid communityId)
    {
        var accountId = User.GetUserId();
        var request = new LeaveCommunityRequest(communityId, accountId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/close"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Close(Guid communityId, CloseCommunityRequest request)
    {
        request.AccountId = User.GetUserId();
        request.DeletedBy = User.GetFullName();
        request.CommunityId = communityId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPut, Route("{communityId:guid}/cms-close"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Close(Guid communityId, CmsCloseCommunityRequest request)
    {
        request.CommunityId = communityId;
        request.Role = User.GetRoleName();
        request.DeletedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/image"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeImage(Guid communityId, ChangeCommunityImageRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CommunityId = communityId;
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{communityId:guid}/image"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteComment(Guid communityId, RemoveCommunityImageRequest request)
    {
        request.ModifiedBy = User.GetEmailAddress();
        request.CommunityId = communityId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS Community güncelleme
    [HttpPut, Route("{communityId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid communityId, UpdateCommunityRequest request)
    {
        request.CommunityId = communityId;
        request.Role = User.GetRoleName();
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{communityId:guid}/image/change_cover_location"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeImageLocation(Guid communityId, ChangeCoverLocationRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CommunityId = communityId;
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("{communityId:guid}/complain"), Authorize]
    [ProducesResponseType(typeof(Response<ComplainCommunityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Complain(Guid communityId, ComplainCommunityRequest request)
    {
        request.AccountId = User.GetUserId();
        request.CommunityId = communityId;
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("/complained-communities"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedCommunitiesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplainedCommunities(int pageIndex, int pageSize)
    {
        var request = new GetComplainedCommunitiesRequest(null, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("/complained-communities/{communityId:guid}"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetComplainedCommunitiesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplainedCommunities(Guid communityId, int pageIndex, int pageSize)
    {
        var request = new GetComplainedCommunitiesRequest(communityId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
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