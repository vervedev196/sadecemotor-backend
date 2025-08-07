using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.StudentComments;

public class GetAllStudentCommentsSpecification : BaseSpecification<StudentComment>
{
    public GetAllStudentCommentsSpecification()
    {
        Criteria = PredicateBuilder.New<StudentComment>(true);
        
        ApplyOrderByDescending(o => o.CreatedUtc);
    }
}