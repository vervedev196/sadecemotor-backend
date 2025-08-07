using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Courses;

public sealed class SearchCoursesSpecification : BaseSpecification<Course>
{
    public SearchCoursesSpecification(string? searchTerm, CourseType? courseType, CourseStatusType? courseStatus, Guid? trainerId, bool? isCertificated, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Course>(true);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(course => EF.Functions.ILike(course.Title, $"%{searchTerm}%"));
        }

        if (courseType.HasValue)
        {
            Criteria = Criteria.And(course => course.CourseType == courseType);
        }

        if (courseStatus.HasValue)
        {
            Criteria = Criteria.And(course => course.CourseStatus == courseStatus);
        }

        if (trainerId.HasValue)
        {
            Criteria = Criteria.And(course => course.TrainerId == trainerId);
        }

        if (isCertificated.HasValue)
        {
            Criteria = Criteria.And(course => course.IsCertificated == isCertificated);
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(course => course.CreatedUtc);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}