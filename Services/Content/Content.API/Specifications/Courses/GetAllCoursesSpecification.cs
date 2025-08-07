using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Courses;

public class GetAllCoursesSpecification : BaseSpecification<Course>
{
    public GetAllCoursesSpecification(params string[] includes)
    {
        Criteria = course => course.CourseStatus == CourseStatusType.Active &&
                             ((course.CourseType == CourseType.Video && course.Lessons.Any(lesson => lesson.Status == LessonStatusType.Active)) || course.CourseType != CourseType.Video);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}