using Content.API.Enums;
using Content.API.Features.Courses.AccountCourses;
using Content.API.Features.Courses.AddLesson;
using Content.API.Features.Courses.ChangeLessonStatus;
using Content.API.Features.Courses.Create;
using Content.API.Features.Courses.GetAll;
using Content.API.Features.Courses.GetById;
using Content.API.Features.Courses.GetCourse;
using Content.API.Features.Courses.GetSimilar;
using Content.API.Features.Courses.RemoveImage;
using Content.API.Features.Courses.Search;
using Content.API.Features.Courses.SetLastVideoPosition;
using Content.API.Features.Courses.Start;
using Content.API.Features.Courses.StudentComments;
using Content.API.Features.Courses.Update;
using Content.API.Features.Courses.UpdateLesson;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("course")]
public class CourseController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllCoursesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCoursesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("similar"), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetSimilarCoursesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SimilarCourses([FromQuery] GetSimilarCoursesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{slug}"), Route("{courseId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetCourseByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySlugOrId(string? slug, Guid? courseId, [FromQuery] bool? getAllLessons)
    {
        var accountId = User.GetUserId();
        var request = new GetCourseByIdRequest(accountId, courseId, slug, getAllLessons ?? false);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("account_courses"), Authorize]
    [ProducesResponseType(typeof(Response<List<GetAllCoursesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountCourses([FromQuery] GetAccountCoursesRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("account-courses"), Authorize]
    [ProducesResponseType(typeof(Response<StartCourseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountCourses(StartCourseRequest request)
    {
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpPut, Route("account-courses/{courseAccountId}"), Authorize]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> GetAccountCourses(Guid courseAccountId, SetLastVideoPositionRequest request)
    {
        request.AccountId = User.GetUserId();
        request.ModifiedBy = User.GetEmailAddress();
        request.CourseAccountId = courseAccountId;
        await sender.Send(request);
        return Accepted();
    }

    // ORTAK
    [HttpGet, Route("student-comments"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetAllStudentCommentsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> StudentComments()
    {
        var request = new GetAllStudentCommentsRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateCourseResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateCourseRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetCourse), new { courseId = response.Data?.Id }, response);
    }

    // CMS
    [HttpPost, Route("{courseId:guid}/lesson"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddLesson(Guid courseId, [FromForm] AddLessonRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        request.CourseId = courseId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPut, Route("{lessonId:Guid}/status"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeLessonSstatus(Guid lessonId, ChangeLessonStatusRequest request)
    {
        request.ModifiedBy = User.GetUserId().ToString();
        request.LessonId = lessonId;
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("{courseId:Guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid courseId, [FromForm] UpdateCourseRequest request)
    {
        request.ModifiedBy = User.GetUserId().ToString();
        request.CourseId = courseId;
        await sender.Send(request);
        return NoContent();
    }

    // CMS Kurs getir
    [HttpPost, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchCourseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(SearchCourseRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Kurs detay getir
    [HttpGet, Route("detail/{courseId:Guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetCourseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCourse(Guid courseId)
    {
        var request = new GetCourseRequest(courseId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpDelete, Route("image/{courseId:Guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveImage(Guid courseId)
    {
        var request = new RemoveCourseImageRequest(courseId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpPut, Route("lesson/{lessonId:Guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid lessonId, [FromForm] UpdateLessonRequest request)
    {
        request.ModifiedBy = User.GetUserId().ToString();
        request.LessonId = lessonId;
        await sender.Send(request);
        return NoContent();
    }
}