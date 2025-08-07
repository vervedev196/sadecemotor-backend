using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetSimilar;

public class GetSimilarCoursesRequest() : IRequest<PagedResponse<GetSimilarCoursesResponse>>
{
    public Guid ReferenceCourseId { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}