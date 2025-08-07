using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.StudentComments;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.StudentComments;

public class GetAllStudentCommentsHandler(IStudentCommentRepository studentCommentRepository, IMapper mapper) : IRequestHandler<GetAllStudentCommentsRequest, Response<List<GetAllStudentCommentsResponse>>>
{
    public Task<Response<List<GetAllStudentCommentsResponse>>> Handle(GetAllStudentCommentsRequest request, CancellationToken cancellationToken)
    {
        var studentCommentsSpecification = new GetAllStudentCommentsSpecification();
        var studentComments = studentCommentRepository.GetAll(studentCommentsSpecification);
        
        var result = mapper.Map<List<GetAllStudentCommentsResponse>>(studentComments);
        var response = new Response<List<GetAllStudentCommentsResponse>>(result);
        return Task.FromResult(response);
    }
}