using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetAll;

public class GetAllCoursesRequest : IRequest<PagedResponse<GetAllCoursesResponse>>
{
    public List<CourseType>? CourseType { get; set; }
    public bool IsFree { get; set; }
    public bool IsCertificated { get; set; }
    public bool IsUpcoming { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public CourseListOrderType? Order { get; set; }
}