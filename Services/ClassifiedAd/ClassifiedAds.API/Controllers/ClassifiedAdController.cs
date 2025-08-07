using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.AddActive;
using ClassifiedAds.API.Features.ClassifiedAds.ChangeStatus;
using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Create;
using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Delete;
using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.GetByAccountId;
using ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.Update;
using ClassifiedAds.API.Features.ClassifiedAdComplaints.Create;
using ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;
using ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaAdded;
using ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaDelete;
using ClassifiedAds.API.Features.ClassifiedAdMedias.Create;
using ClassifiedAds.API.Features.ClassifiedAdMedias.Delete;
using ClassifiedAds.API.Features.ClassifiedAdMedias.Update;
using ClassifiedAds.API.Features.ClassifiedAds.CheckMetadata;
using ClassifiedAds.API.Features.ClassifiedAds.Complete;
using ClassifiedAds.API.Features.ClassifiedAds.Create;
using ClassifiedAds.API.Features.ClassifiedAds.Delete;
using ClassifiedAds.API.Features.ClassifiedAds.DeleteLatestDrafts;
using ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdList;
using ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;
using ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAdsByAccountId;
using ClassifiedAds.API.Features.ClassifiedAds.GetById;
using ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;
using ClassifiedAds.API.Features.ClassifiedAds.GetBySearchAndFilter;
using ClassifiedAds.API.Features.ClassifiedAds.GetBySearchTerm;
using ClassifiedAds.API.Features.ClassifiedAds.GetClassifiedAds;
using ClassifiedAds.API.Features.ClassifiedAds.GetPreview;
using ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;
using ClassifiedAds.API.Features.ClassifiedAds.GetShowcase;
using ClassifiedAds.API.Features.ClassifiedAds.GetShowcaseList;
using ClassifiedAds.API.Features.ClassifiedAds.GetSimilarAds;
using ClassifiedAds.API.Features.ClassifiedAds.LatestDraft;
using ClassifiedAds.API.Features.ClassifiedAds.MarkAsPassive;
using ClassifiedAds.API.Features.ClassifiedAds.StatusChange;
using ClassifiedAds.API.Features.ClassifiedAds.Update;
using ClassifiedAds.API.Features.ClassifiedAds.UpdateById;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("listing")]
public class ClassifiedAdController(ISender sender, IBus bus) : ControllerBase
{
    // ORTAK
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(CreateClassifiedAdRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        request.CustomerId = User.GetUserId();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(Create), new { listingId = response.Data?.Id }, response);
    }

    // ORTAK
    [HttpPost, Route("check_metadata"), Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckMetadata(CheckMetadataRequest request)
    {
        await sender.Send(request);
        return Ok();
    }

    // ORTAK
    [HttpPut, Route("{listingId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid listingId, UpdateClassifiedAdRequest request)
    {
        request.Id = listingId;
        request.ModifiedBy = User.GetUserId().ToString();
        request.CustomerId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("{classifiedAdNumber:int}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAsPassive(int classifiedAdNumber, MarkAsPassiveRequest request)
    {
        request.ClassifiedAdNumber = classifiedAdNumber;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPost, Route("complaint"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<CreateClassifiedAdComplaintResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateComplaint(CreateClassifiedAdComplaintRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(Create), new { complaintId = response.Data?.Id }, response);
    }

    // ORTAK
    [HttpPost, Route("filter"), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<ClassifiedAdsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByFilter(GetClassifiedAdsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("latest_draft"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<LatestDraftAdsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatestDraft()
    {
        var customerId = User.GetUserId();
        var request = new LatestDraftAdsRequest(customerId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpDelete, Route("latest_draft"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteLatestDrafts()
    {
        var customerId = User.GetUserId();
        var modifiedBy = User.GetEmailAddress();
        var request = new DeleteLatestDraftAdsRequest(customerId, modifiedBy);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpPut, Route("{listingId:guid}/complete"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Complete(Guid listingId, [FromQuery] CompleteRequestType requestType)
    {
        var user = User.GetUserId().ToString();
        var request = new CompleteAdsRequest(listingId, requestType, user);
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("{classifiedAdNumber:int}/detail"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<GetByNumberResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByNumber(int classifiedAdNumber)
    {
        var accountId = User.GetUserId();
        var request = new GetByNumberRequest(classifiedAdNumber, accountId);
        var response = await sender.Send(request);
        if (response.Data != null && response.Data.AccountId != accountId)
        {
            await bus.Publish(new ClassifiedAdViewedEvent(response.Data.Id));
        }

        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{listingId:guid}/preview"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<GetPreviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Preview(Guid listingId)
    {
        var request = new GetPreviewRequest(listingId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("{listingId:guid}/change_status"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid listingId, ChangeClassifiedAdStatusRequest request)
    {
        request.Id = listingId;
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpDelete, Route("{listingId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid listingId)
    {
        var deletedBy = User.GetUserId().ToString();
        var request = new DeleteClassifiedAdRequest(listingId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("showcase"), AllowAnonymous]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<GetShowcaseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Showcase([FromQuery] Guid? vehicleTypeId)
    {
        var request = new GetShowcaseRequest(vehicleTypeId);
        var response = await sender.Send(request);

        if (response.Data != null)
        {
            await bus.Publish(new ClassifiedAdPublishedInShowcaseEvent(response.Data.Select(s => s.Id).ToList()));
        }

        return Ok(response);
    }
    
    [HttpGet, Route("showcase-list"), AllowAnonymous]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<PagedResponse<GetShowcaseResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Showcase([FromQuery] GetShowcaseListRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("search"), AllowAnonymous]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<List<GetClassifiedAdsBySearchTermResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(string searchTerm)
    {
        var accountId = User.GetUserId();
        var request = new GetClassifiedAdsBySearchTermRequest(searchTerm, accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("accelerate/{classifiedAdId:guid}"), Authorize, Obsolete("Use PUT instead")]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<CreateClassifiedAdAcceleratePackageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddAccelerate(Guid classifiedAdId,
        CreateClassifiedAdAcceleratePackageRequest request)
    {
        request.ClassifiedAdId = classifiedAdId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPut, Route("accelerate/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateAccelerate(Guid classifiedAdId,
        UpdateClassifiedAdAcceleratePackageRequest request)
    {
        request.ClassifiedAdId = classifiedAdId;
        request.ModifiedBy = User.GetEmailAddress();
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return Created();
    }

    [HttpDelete, Route("accelerate/{classifiedAdId:guid}/{acceleratePackagePriceId:guid}"), Authorize,
     Obsolete("Use PUT instead")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAccelerate(Guid classifiedAdId, Guid acceleratePackagePriceId)
    {
        var request = new DeleteClassifiedAdAcceleratePackageRequest(classifiedAdId, acceleratePackagePriceId);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [RequestSizeLimit(600_000_000), RequestFormLimits(MultipartBodyLengthLimit = 600_000_000)]
    [HttpPost, Route("{listingId:guid}/media"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<CreateClassifiedAdMediaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateMedia(Guid listingId, [FromForm] CreateClassifiedAdMediaRequest request)
    {
        request.ClassifiedAdId = listingId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [RequestSizeLimit(600_000_000), RequestFormLimits(MultipartBodyLengthLimit = 600_000_000)]
    [HttpPost, Route("{listingId:guid}/cms-media"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<CreateCmsClassifiedAdMediaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateMedia(Guid listingId, [FromForm] CreateCmsClassifiedAdMediaRequest request)
    {
        request.ClassifiedAdId = listingId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [RequestSizeLimit(600_000_000), RequestFormLimits(MultipartBodyLengthLimit = 600_000_000)]
    [HttpPut, Route("{listingId:guid}/media/{mediaId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateMedia(Guid listingId, Guid mediaId, UpdateClassifiedAdMediaRequest request)
    {
        request.ClassifiedAdMediaId = mediaId;
        request.ClassifiedAdId = listingId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpDelete, Route("{listingId:guid}/media/{mediaId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteMedia(Guid mediaId, Guid listingId)
    {
        var userEmail = User.GetEmailAddress();
        var request = new DeleteClassifiedAdMediaRequest(mediaId, userEmail, userEmail, listingId);
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpDelete, Route("{listingId:guid}/cms-media/{mediaId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCmsMedia(Guid mediaId)
    {
        var userEmail = User.GetEmailAddress();
        var request = new DeleteCmsClassifiedAdMediaRequest(mediaId, userEmail, userEmail);
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("related-links"), AllowAnonymous]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<List<GetRelatedLinksResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMedias(Guid categoryId, Guid brandId, Guid brandModelId)
    {
        var request = new GetRelatedLinksRequest(categoryId, brandId, brandModelId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("account-listings"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAccountClassifiedAdsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountClassifiedAds([FromQuery] GetAccountClassifiedAdsRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("account-listings/{accountId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAccountClassifiedAdsByAccountIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountClassifiedAdsById(Guid accountId,
        [FromQuery] GetAccountClassifiedAdsByAccountIdRequest request)
    {
        request.AccountId = accountId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("similar-listings"), AllowAnonymous]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<List<GetAccountClassifiedAdsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSimilarClassifiedAds([FromQuery] GetSimilarAdsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpPost, Route("filter-search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetClassifiedAdsBySearchAndFilterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchAndFilter(GetClassifiedAdsBySearchAndFilterRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("account-classified-ad-list/{accountId:guid}"), Authorize]
    [ProducesResponseType((typeof(PagedResponse<GetAccountClassifiedAdListResponse>)), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountClassifiedAdList(Guid accountId, [FromQuery] GetAccountClassifiedAdListRequest request)
    {
        request.AccountId = accountId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{classifiedAdId:guid}/detail"), Authorize]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<GetClassifiedAdByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid classifiedAdId)
    {
        var request = new GetClassifiedAdByIdRequest(classifiedAdId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPut, Route("update/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateById(Guid classifiedAdId, UpdateClassifiedAdByIdRequest request)
    {
        request.Id = classifiedAdId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("accelerate/add/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddActiveAccelerate(Guid classifiedAdId, AddActiveClassifiedAdAcceleratePackageRequest request)
    {
        request.ClassifiedAdId = classifiedAdId;
        request.CreatedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("{classifiedAdId:guid}/complaints"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetClassifiedAdComplatinsByClassifiedAdIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetComplaintsByClassifiedAdId(Guid classifiedAdId, int pageIndex, int pageSize)
    {
        var request = new GetClassifiedAdComplatinsByClassifiedAdIdRequest(classifiedAdId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("accelerate-packages/{accountId:guid}"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAcceleratePackagesByAccountIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByAccountId(Guid accountId, int pageIndex, int pageSize)
    {
        var request = new GetAcceleratePackagesByAccountIdRequest(accountId, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPut, Route("{classifiedAdId:guid}/set-status"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> StatusChange(Guid classifiedAdId, ClassifiedAdStatusChangeRequest request)
    {
        request.ClassifiedAdId = classifiedAdId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}