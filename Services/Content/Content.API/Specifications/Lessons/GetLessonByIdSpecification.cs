using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Lessons;

public sealed class GetLessonByIdSpecification : BaseSpecification<Lesson>
{
    public GetLessonByIdSpecification(Guid lessonId, params string[] includes)
    {
        Criteria = lesson => lesson.LessonId == lessonId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}