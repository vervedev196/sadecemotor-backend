using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.StudentComments;

public class GetAllStudentCommentsRequest : IRequest<Response<List<GetAllStudentCommentsResponse>>>
{
    
}